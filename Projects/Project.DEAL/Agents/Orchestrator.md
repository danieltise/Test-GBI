# Orchestrator Agent

## Overview

The **Orchestrator** is the central controller for the test generation pipeline. It manages state, routes work between agents in strict sequential order, and enforces quality gates between stages.

**Architecture:** Sequential pipeline with controlled branching (subagents) only inside Test Design and Review stages.

---

## Pipeline Stages

```
┌────────────────────────────────────────────────────────────────────────────┐
│                           ORCHESTRATOR                                      │
│                    (Controls flow and state)                                 │
└────────────────────────────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────┐
│ 1. Requirements     │  Parse requirements document → structured output
│    Agent             │  
└─────────────────────┘
        │
        ▼
┌─────────────────────┐
│ 2. Test Design      │  Generate test cases from structured requirements
│    Agent             │  (subagents: GapAnalysis, ScenarioDecomposition)
└─────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ 3. HUMAN EXTRACTION GATE                                                 │
│    Pipeline PAUSES here. User reviews test cases and extracts them       │
│    for Zephyr/Jira upload. User signals "continue" to resume pipeline.  │
└─────────────────────────────────────────────────────────────────────────┘
        │ (user approval)
        ▼
┌─────────────────────┐
│ 4. Automation       │  Generate .feature files ONLY (no C# code)
│    Generation Agent  │  
└─────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ 4b. HUMAN FEATURE REVIEW GATE                                           │
│     Pipeline PAUSES here. User reviews generated feature files.         │
│     No C# code exists yet. User signals "continue" to proceed.         │
└─────────────────────────────────────────────────────────────────────────┘
        │ (user approval)
        ▼
┌─────────────────────┐
│ 4c. Code Generation │  Generate C# code from approved feature files
│     Agent            │  (Steps, Pages, Selectors, Validators)
└─────────────────────┘
        │
        ▼
┌─────────────────────┐
│ 5. Review / Critic  │  Quality gate: coverage, style, framework compliance
│    Agent             │  (subagents: CoverageCheck, FrameworkCompliance)
└─────────────────────┘
        │
        ├── PASS ──▶ Continue to Export
        │
        └── FAIL ──▶ Route back to specific upstream stage (NOT full restart)
                     │
                     ├── Coverage gap → back to Test Design (stage 2)
                     ├── Framework violation → back to Automation Generation (stage 4)
                     └── Requirements gap → back to Requirements (stage 1)
        │
        ▼
┌─────────────────────┐
│ 6. Export Agent      │  Format final artifacts (Markdown, CSV, feature files)
└─────────────────────┘
```

---

## State Object

The Orchestrator maintains a single source of truth state object passed between agents:

```json
{
  "pipelineId": "PIPE-{timestamp}",
  "currentStage": "1_requirements | 2_test_design | 3_human_gate | 4_automation | 4b_human_feature_gate | 4c_code_generation | 5_review | 6_export",
  "status": "in_progress | paused_at_gate | early_exit_completed | review_failed | completed",
  
  "mode": "full | test_cases_only",
  "stopAfterStage": null,

  "input": {
    "requirementsDocument": "path/to/requirements.md or .pdf",
    "existingFeatureFiles": ["path/to/feature1.feature", "..."],
    "htmlFiles": ["path/to/screen.html"],
    "projectName": "string",
    "region": "NL | DE | Both",
    "coverageMode": "full | gap_analysis | comprehensive"
  },

  "stage1_output": {
    "functionalAreas": [],
    "stateTransitions": [],
    "integrations": [],
    "authorizationFlows": [],
    "businessRules": [],
    "userTypes": [],
    "openQuestions": [],
    "requirementsMap": {}
  },

  "stage2_output": {
    "testCases": [],
    "traceabilityMatrix": {},
    "coverageSummary": {},
    "gapAnalysis": {},
    "testCasePackPath": "path/to/Intermediary Testcases/{name}_TestCases.md"
  },

  "stage3_output": {
    "humanApproval": "pending | approved | approved_with_changes",
    "extractedForZephyr": true,
    "userNotes": "string",
    "approvedTestCaseIds": ["TC-001", "TC-002", "..."]
  },

  "stage4_output": {
    "featureFiles": ["path/to/IntermediaryFeatures/{name}.feature"],
    "newStepMarkers": [],
    "reusedSteps": [],
    "uncertainDuplicates": [],
    "todoPlaceholders": [],
    "identifiedPages": [],
    "identifiedSelectors": []
  },

  "stage4b_output": {
    "humanApproval": "pending | approved | approved_with_changes | rejected",
    "reviewedFeatureFiles": [],
    "userNotes": "string",
    "manualEditsApplied": false,
    "regenerateRequested": []
  },

  "stage4c_output": {
    "codeFiles": {
      "steps": [],
      "pages": [],
      "selectors": [],
      "validators": [],
      "pagesInitChanges": []
    },
    "newStepImplementations": [],
    "reusedSteps": [],
    "todoPlaceholders": []
  },

  "stage5_output": {
    "reviewResult": "pass | fail",
    "coverageScore": 0.0,
    "frameworkComplianceScore": 0.0,
    "issues": [],
    "routeBackTo": null
  },

  "stage6_output": {
    "exportedFiles": [],
    "formats": ["markdown", "csv", "feature"]
  }
}
```

---

## Routing Rules

### Forward Routing (Normal Flow)

| From Stage | To Stage | Condition |
|-----------|----------|-----------|
| 1. Requirements | 2. Test Design | Requirements parsed successfully, ≥1 functional area identified |
| 2. Test Design | 3. Human Gate | ≥1 test case generated with traceability |
| 3. Human Gate | **EXIT** | `mode = test_cases_only` → pipeline ends with `early_exit_completed` |
| 3. Human Gate | 4. Automation | `mode = full` AND user signals approval (with or without changes) |
| 4. Automation | 4b. Human Feature Gate | ≥1 feature file generated |
| 4b. Human Feature Gate | 4. Automation | User requests regeneration of specific feature files |
| 4b. Human Feature Gate | 4c. Code Generation | User signals approval (with or without changes) |
| 4c. Code Generation | 5. Review | Code generation complete, all #[NEW STEP] markers have implementations |
| 5. Review | 6. Export | Review result = PASS |

### Backward Routing (Review Failures)

| Review Issue | Route Back To | What Gets Reprocessed |
|-------------|---------------|----------------------|
| Missing test coverage for documented requirements | Stage 2 (Test Design) | Only the gap areas |
| Framework convention violations in code | Stage 4 (Automation) | Only the violating files |
| Requirements misinterpreted | Stage 1 (Requirements) | Full re-parse of affected sections |
| Test case structure issues | Stage 2 (Test Design) | Only the flagged test cases |

### Gate Rules

| Gate | Pass Criteria | Fail Action |
|------|--------------|-------------|
| Requirements → Test Design | All functional areas extracted, ≥1 state transition or user action identified | Re-parse with broader keyword scan |
| Test Design → Human Gate | ≥1 TC per functional area, traceability matrix complete | Flag gaps for user review |
| Human Gate → Automation | `mode = full` AND user explicit approval | If `mode = test_cases_only`: pipeline exits cleanly. Otherwise: pipeline stays paused |
| Automation → Human Feature Gate | Feature file(s) syntactically valid, step markers present | Regenerate with error context |
| Human Feature Gate → Code Generation | User explicit approval of feature files | If rejected: route back to Automation (stage 4). Pipeline stays paused until approval |
| Code Generation → Review | All `#[NEW STEP]` markers have step definitions, new pages registered | Regenerate with error context |
| Review → Export | Coverage ≥ 90%, compliance ≥ 90% | Route back per issue type |

---

## Agent Invocation

### How to Invoke Each Stage

| Stage | Agent File | Skills Used |
|-------|-----------|-------------|
| 1 | [1_RequirementsAgent.md](1_RequirementsAgent.md) | [Parsing](Skills/Parsing.md) |
| 2 | [2_TestDesignAgent.md](2_TestDesignAgent.md) | [Parsing](Skills/Parsing.md), [RiskExpansion](Skills/RiskExpansion.md), [Formatting](Skills/Formatting.md) |
| 3 | [3_HumanExtractionGate.md](3_HumanExtractionGate.md) | [Formatting](Skills/Formatting.md) |
| 4 | [4_AutomationGenerationAgent.md](4_AutomationGenerationAgent.md) | [FrameworkConventions](Skills/FrameworkConventions.md), [Formatting](Skills/Formatting.md) |
| 4b | [4b_HumanFeatureReviewGate.md](4b_HumanFeatureReviewGate.md) | [Formatting](Skills/Formatting.md) |
| 4c | [4c_CodeGenerationAgent.md](4c_CodeGenerationAgent.md) | [FrameworkConventions](Skills/FrameworkConventions.md), [Formatting](Skills/Formatting.md) |
| 5 | [5_ReviewCriticAgent.md](5_ReviewCriticAgent.md) | [FrameworkConventions](Skills/FrameworkConventions.md), [Parsing](Skills/Parsing.md) |
| 6 | [6_ExportAgent.md](6_ExportAgent.md) | [Formatting](Skills/Formatting.md) |

### Subagent Permissions

| Parent Agent | Allowed Subagents | Purpose |
|-------------|-------------------|---------|
| Test Design Agent | [TestDesign_GapAnalysis](Subagents/TestDesign_GapAnalysis.md) | Analyze existing features for coverage gaps |
| Test Design Agent | [TestDesign_ScenarioDecomposition](Subagents/TestDesign_ScenarioDecomposition.md) | Break complex requirements into atomic test cases |
| Review/Critic Agent | [Review_CoverageCheck](Subagents/Review_CoverageCheck.md) | Verify requirement-to-test traceability |
| Review/Critic Agent | [Review_FrameworkCompliance](Subagents/Review_FrameworkCompliance.md) | Check code against DEAL framework conventions |

**No other agents may spawn subagents.**

---

## Usage

### Pipeline Modes

| Mode | Stages Executed | Use When |
|------|----------------|----------|
| **Full pipeline** | 1 → 2 → 3 (pause) → 4 → 5 → 6 | You want test cases AND automation code in one session |
| **Test cases only** | 1 → 2 → 3 (early exit) | You only need test cases now; automation comes later |
| **Resume from exit** | 4 → 5 → 6 | You previously did "test cases only" and now want to automate |

---

### Starting the Full Pipeline

```
Input: Requirements document (PDF, markdown, or text)
Optional: Existing feature files, HTML files, project context

Command: "Run the test generation pipeline for [requirements document]"
```

Pipeline runs stages 1 → 2 → 3 (pauses at Human Gate) → 4 → 5 → 6.

---

### Early-Exit Mode (Test Cases Only)

Use this when you want to generate and review test cases without proceeding to automation.

```
Command: "Generate test cases only for [requirements document]"
   or:  "Run pipeline in test-cases-only mode for [requirements document]"
```

**What happens:**
1. Stage 1 (Requirements) runs → parses requirements
2. Stage 2 (Test Design) runs → generates test cases
3. Stage 3 (Human Gate) runs → presents test cases for review and Zephyr extraction
4. Pipeline **stops** with status `early_exit_completed`
5. State object is preserved (saved in the test case pack header)

**Outputs saved:**
- Test case pack: `Intermediary Testcases/{projectName}_TestCases.md`
- Traceability matrix and coverage summary included
- CSV export available for Zephyr bulk import
- Stage 1 + 2 + 3 outputs retained in state for later resumption

**Orchestrator sets:**
```json
{
  "mode": "test_cases_only",
  "stopAfterStage": "3_human_gate",
  "status": "early_exit_completed"
}
```

---

### Resuming from Early Exit (Continue to Automation)

Use this when you previously ran "test cases only" and now want to generate automation code.

```
Command: "Resume pipeline from [test case pack path] - generate automation"
   or:  "Continue automation for {projectName}_TestCases.md"
   or:  "Resume pipeline - test cases approved, generate automation"
```

**What happens:**
1. Orchestrator loads the existing test case pack from `Intermediary Testcases/`
2. Reconstructs stage 1 + 2 + 3 outputs from the saved state
3. Resumes at **Stage 4** (Automation Generation)
4. Continues through Stage 5 (Review) → Stage 6 (Export)

**Requirements for resumption:**
- The test case pack file must exist in `Intermediary Testcases/`
- User must confirm which test cases to automate (all, or a subset by ID)
- Optional: provide updated/additional feature files for gap analysis context

**Orchestrator sets:**
```json
{
  "mode": "full",
  "stopAfterStage": null,
  "status": "in_progress",
  "currentStage": "4_automation",
  "stage3_output": {
    "humanApproval": "approved",
    "approvedTestCaseIds": ["TC-001", "TC-002", "..."]
  }
}
```

---

### Resuming After Human Gate (During Full Pipeline)

```
Command: "Continue pipeline - test cases approved"
   or:  "Continue pipeline - test cases approved with changes: [notes]"
```

This is for the normal full-pipeline flow where Stage 3 pauses and you signal to continue.

---

### Checking Pipeline Status

The Orchestrator reports current stage, completion percentage, mode, and any blockers.

---

## Output Locations

| Stage | Output Location | Format |
|-------|----------------|--------|
| 1. Requirements | State object (in-memory) | JSON |
| 2. Test Design | `Intermediary Testcases/{name}_TestCases.md` | Markdown |
| 3. Human Gate | User extracts from Intermediary Testcases | Markdown + CSV |
| 4. Automation | `IntermediaryFeatures/{name}.feature` + project code | Feature + C# |
| 5. Review | State object (in-memory) | JSON |
| 6. Export | User-specified location | Markdown, CSV, Feature |

**RULE**: No agent writes directly to `Projects/Project.DEAL/Features/`. All generated feature files go to `IntermediaryFeatures/` for review. Code files are written to the project structure only by the Automation Generation Agent (stage 4) after passing through stages 2-3.
