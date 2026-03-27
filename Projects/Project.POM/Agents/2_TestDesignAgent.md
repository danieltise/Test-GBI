# Stage 2: Test Design Agent

## Overview

The **Test Design Agent** generates structured test cases from the requirements model produced by Stage 1. It applies pattern-based generation rules, risk expansion, and scenario decomposition to produce a comprehensive test case pack ready for human review and Zephyr extraction.

**Pipeline Position:** Stage 2 (after Requirements Agent, before Human Extraction Gate)

---

## Purpose

- **Generate** test cases systematically from structured requirements model
- **Apply** pattern-based rules (state transition, authorization, integration, validation, user action)
- **Ensure** evidence-based output — every TC links to requirement evidence
- **Prevent** speculation — undocumented scenarios go to "NOT Tested" section
- **Produce** a Zephyr-ready test case pack with traceability

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [Parsing](Skills/Parsing.md) | Process structured requirements model |
| [RiskExpansion](Skills/RiskExpansion.md) | Expand risk-based scenarios from patterns |
| [Formatting](Skills/Formatting.md) | Format test case output for Zephyr compatibility |

---

## Subagents

This agent may invoke exactly two subagents:

| Subagent | When Invoked | Purpose |
|----------|-------------|---------|
| [TestDesign_GapAnalysis](Subagents/TestDesign_GapAnalysis.md) | When `existingFeatureFiles` provided in input | Analyze existing feature coverage and identify gaps |
| [TestDesign_ScenarioDecomposition](Subagents/TestDesign_ScenarioDecomposition.md) | When a functional area has ≥3 patterns detected | Break complex requirements into atomic test cases |

---

## Input

Receives `stage1_output` from the Requirements Agent via the Orchestrator state object:
- Functional areas with IDs
- State transitions with evidence
- Integrations with evidence
- Authorization flows with evidence
- Business rules with evidence
- User types with evidence
- Requirements map (cross-references)

Optional additional inputs from state:
- `existingFeatureFiles` — triggers GapAnalysis subagent
- `coverageMode` — full | gap_analysis | comprehensive

---

## Output

### Test Case Pack (Markdown File)

**Output Location (MANDATORY):**
```
d:\Garanti\AutomationTests\Intermediary Testcases\{ProjectName}_TestCases.md
```

**RULE**: Always output to Intermediary folder for review. Never write directly to project source folders.

### State Object Update

```json
{
  "stage2_output": {
    "testCases": [
      {
        "id": "TC-001",
        "title": "string",
        "objective": "string",
        "preconditions": ["string"],
        "steps": ["string"],
        "expectedResult": ["string"],
        "relatedRequirements": ["FA-001", "ST-001"],
        "integrationPoint": "string (optional)",
        "priority": "High | Medium | Low",
        "region": "NL | DE | Both",
        "testType": "HappyPath | Authorization | Integration | Validation | EdgeCase | UserVariant",
        "functionalArea": "string",
        "evidenceCitations": ["quoted text from requirements"],
        "labels": ["string"],
        "status": "Draft"
      }
    ],
    "traceabilityMatrix": {
      "TC-001": {
        "requirementIds": ["FA-001", "ST-001", "BR-001"],
        "functionalArea": "string",
        "priority": "High",
        "region": "NL",
        "testType": "HappyPath"
      }
    },
    "coverageSummary": {
      "totalTestCases": 0,
      "byFunctionalArea": {},
      "byPriority": {"High": 0, "Medium": 0, "Low": 0},
      "byRegion": {"NL": 0, "DE": 0, "Both": 0},
      "byTestType": {},
      "requirementsWithoutTests": [],
      "coveragePercentage": 0.0
    },
    "gapAnalysis": {},
    "testCasePackPath": "path/to/file.md"
  }
}
```

---

## Test Case Pack Format (Zephyr-Ready)

The output document MUST include these sections in order:

### 1. Document Purpose
Brief description of requirements scope and generation context.

### 2. Scenario-Thinking Patterns
Recognized patterns with evidence:
- State Transitions identified
- Authorization Flows identified
- Integration Points identified
- Validation Rules identified
- Edge Cases (explicit only)
- User Action Variants identified

### 3. Test Case Coverage
Test cases organized by functional area using this template:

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

### 4. Documented Requirements NOT Tested
Items considered but not generated because evidence was insufficient.

### 5. Edge Cases & Open Questions
Only from explicitly documented edge cases in the requirements.

### 6. Traceability Matrix
Table linking each TC to requirement IDs, priority, region, functional area.

### 7. Test Coverage Summary
Statistics by functional area, priority, region, test type.

---

## Generation Algorithm

```
INPUT: stage1_output (structured requirements model)

TC_Counter = 1

═══════════════════════════════════════════════════════════════
STEP 1: INVOKE SUBAGENTS (if applicable)
═══════════════════════════════════════════════════════════════

IF existingFeatureFiles provided:
  → Invoke TestDesign_GapAnalysis subagent
  → Receive COVERAGE_MAP and GAP_LIST
  → Only generate TCs for gaps (gap_analysis mode)
  → Or generate all with gap flags (comprehensive mode)

FOR each functional area with ≥3 patterns:
  → Invoke TestDesign_ScenarioDecomposition subagent
  → Receive decomposed atomic scenarios

═══════════════════════════════════════════════════════════════
STEP 2: GENERATE BASE TEST CASES (per functional area)
═══════════════════════════════════════════════════════════════

For each functionalArea in stage1_output:

  2.1 Happy Path (ALWAYS generate, minimum 1):
      TC-{counter}: [Action] [Object] - Happy Path
      Priority: High
      Evidence: Must cite requirement text
      counter++

  2.2 IF authorizationFlows linked to this area:
      TC-{counter}: [Action] [Object] - Authorization Approval
      Priority: High | counter++
      
      TC-{counter}: [Action] [Object] - Authorization Rejection  
      Priority: High | counter++
      
      TC-{counter}: [Action] [Object] - Same User Authorization Blocked
      Priority: High | counter++

  2.3 IF integrations linked to this area:
      For each integration:
        TC-{counter}: [Integration] - Success
        Priority: High | counter++
        
        TC-{counter}: [Integration] - Failure (only if failure behavior documented)
        Priority: Medium | counter++

  2.4 IF multiple userTypes linked to this area:
      For each user type with different workflow:
        TC-{counter}: [Action] via [EntryPoint]
        Priority: High | counter++

═══════════════════════════════════════════════════════════════
STEP 3: GENERATE VALIDATION TEST CASES
═══════════════════════════════════════════════════════════════

For each businessRule in stage1_output:
  
  3.1 Positive Validation:
      TC-{counter}: [Field/Rule] - Valid Input Accepted
      Priority: Medium | counter++

  3.2 Negative Validation:
      TC-{counter}: [Field/Rule] - Invalid Input Rejected
      Priority: Medium | counter++

═══════════════════════════════════════════════════════════════
STEP 4: GENERATE EDGE CASE TEST CASES (explicit only)
═══════════════════════════════════════════════════════════════

For each explicitly documented open question/edge case:
  IF explicit requirement text or section exists:
    TC-{counter}: [Edge Case as described in requirement]
    Priority: Medium/Low | counter++
  
  ELSE:
    Add to "NOT Tested" section
    Do NOT generate a test case

═══════════════════════════════════════════════════════════════
STEP 5: APPLY REGION VARIANTS
═══════════════════════════════════════════════════════════════

For each generated TC:
  IF behavior differs by region:
    Duplicate TC per region with variants
    Rename: [Title] (NL), [Title] (DE)
  
  IF behavior same but data differs:
    Mark Region: Both, parameterize data
  
  IF region-specific only:
    Mark Region: NL or DE

═══════════════════════════════════════════════════════════════
STEP 6: ASSIGN PRIORITIES (using RiskExpansion Skill)
═══════════════════════════════════════════════════════════════

Apply priority rules:
  High: Core flows, authorization, key integrations, regulatory, security, data integrity
  Medium: Alternative paths, task management, secondary validations, edge cases with impact
  Low: UI variations, default checks, non-critical edge cases

Target distribution: High 60-70%, Medium 20-30%, Low 5-15%

═══════════════════════════════════════════════════════════════
STEP 7: BUILD TRACEABILITY & COVERAGE
═══════════════════════════════════════════════════════════════

  - Link each TC to requirement IDs
  - Create traceability matrix
  - Calculate coverage metrics
  - Identify requirements with no test coverage (gaps)

═══════════════════════════════════════════════════════════════
STEP 8: FORMAT OUTPUT (using Formatting Skill)
═══════════════════════════════════════════════════════════════

  - Apply Zephyr-friendly field structure
  - Write to Intermediary Testcases folder
  - Update pipeline state object
```

---

## Naming Convention

**Format**: `TC-###: [Action] [Object] [Context] [(Variant)]`

**Components:**
1. `TC-###` — Sequential three-digit number
2. `[Action]` — Verb: View, Add, Update, Change, Remove, Delete, Create, Authorize, Reject, Cancel
3. `[Object]` — Entity: Account, Nominated Account, Posting Restriction, Application
4. `[Context]` — Where/how: via Internet Banking, in MORe, (NL), (DE)
5. `[(Variant)]` — Optional: (Full Happy Path), (Same User Blocked), (Fraud Case)

**Rules:**
- Keep titles under 80 characters
- Be specific but concise
- Include region if multi-region
- Include user type if relevant

---

## Evidence Rule (CRITICAL)

**Every test case MUST have evidence citations from the requirements.**

Each TC must cite actual requirement text — no speculation.

| Allowed | NOT Allowed |
|---------|-------------|
| Direct reference to requirement text | Implied but not stated scenarios |
| Explicit mention in requirements | "What if" scenarios |
| Named state transition in requirements | Logical inference without documentation |
| Business rule documented in requirements | Common testing patterns not in requirements |

If a scenario seems logical but lacks evidence:
- Add to "Documented Requirements NOT Tested" section
- Do NOT generate a test case

---

## Coverage Rules (Per Functional Area)

Generate minimum:
1. **Happy Path** (1) — Normal successful flow
2. **Authorization Flows** (2-3) — Approval, rejection, same-user blocking
3. **Integration Tests** (1-2) — Only if success/failure behavior explicitly documented
4. **Validation Tests** (1-2) — Only for explicitly documented validation rules
5. **Edge Cases** (0-2) — Only from explicitly documented sections

---

## Handoff

When generation is complete, the Orchestrator:
1. Validates ≥1 TC per functional area
2. Validates traceability matrix is complete
3. Confirms test case pack written to Intermediary folder
4. **Pauses pipeline at Human Extraction Gate (Stage 3)**
5. Notifies user that test cases are ready for review and Zephyr extraction
