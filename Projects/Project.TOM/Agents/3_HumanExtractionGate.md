# Stage 3: Human Extraction Gate

## Overview

The **Human Extraction Gate** is a mandatory pause point in the pipeline where the user reviews generated test cases, extracts them for Zephyr/Jira upload, and signals approval to continue.

**Pipeline Position:** Stage 3 (after Test Design Agent, before Automation Generation Agent)

---

## Purpose

- **Pause** the pipeline to give the user full control over test case review
- **Present** test cases in Zephyr-friendly format for easy extraction
- **Allow** the user to approve, modify, or reject test cases before automation
- **Track** which test cases were extracted and approved

---

## How It Works

### 1. Pipeline Pauses Automatically

After the Test Design Agent completes Stage 2, the Orchestrator automatically pauses the pipeline and notifies the user:

```
═══════════════════════════════════════════════════════════════
  PIPELINE PAUSED — Human Extraction Gate
═══════════════════════════════════════════════════════════════

  Test cases generated: {count}
  Location: Intermediary Testcases/{name}_TestCases.md
  
  Actions available:
    1. Review test cases in the file above
    2. Extract test cases for Zephyr/Jira upload
    3. Signal "continue" to resume the pipeline
  
  Resume commands:
    "Continue pipeline - test cases approved"
    "Continue pipeline - approved with changes: [your notes]"
    "Continue pipeline - skip these TCs: TC-005, TC-012"
═══════════════════════════════════════════════════════════════
```

### 2. User Extracts Test Cases

The test case pack at `Intermediary Testcases/{name}_TestCases.md` contains Zephyr-friendly fields:

| Zephyr Field | Source in Test Case Pack |
|-------------|------------------------|
| **Summary** | TC title (TC-###: [Title]) |
| **Description / Objective** | Objective field |
| **Preconditions** | Preconditions field |
| **Test Steps** | Steps field (numbered) |
| **Expected Result** | Expected Result field |
| **Priority** | Priority field (High/Medium/Low) |
| **Labels** | Labels field + Region |
| **Component** | Functional Area |
| **Linked Requirements** | Related Requirements field |

### 3. Optional: CSV Export

If the user wants CSV for bulk Zephyr import, they can request:
```
"Export test cases as CSV for Zephyr import"
```

The Export Agent (Stage 6) can be invoked early for this purpose. CSV columns:

```csv
TestCaseID,Summary,Preconditions,TestSteps,ExpectedResult,Priority,Labels,Component,LinkedRequirements
```

### 4. User Signals Approval

The user resumes the pipeline with one of:

| Command | Effect |
|---------|--------|
| `"Continue pipeline - test cases approved"` | All TCs proceed to Stage 4 |
| `"Continue pipeline - approved with changes: [notes]"` | TCs proceed with user modifications noted |
| `"Continue pipeline - skip these TCs: TC-005, TC-012"` | Excluded TCs are removed from Stage 4 input |
| `"Reject and regenerate"` | Pipeline routes back to Stage 2 with feedback |

---

## State Object Update

```json
{
  "stage3_output": {
    "humanApproval": "approved | approved_with_changes | rejected",
    "extractedForZephyr": true,
    "userNotes": "Optional user notes or modifications",
    "approvedTestCaseIds": ["TC-001", "TC-002", "TC-003"],
    "excludedTestCaseIds": ["TC-005"],
    "zephyrExportPath": "path/to/csv (if exported)"
  }
}
```

---

## Stable Test Case IDs

Test case IDs (TC-###) remain stable across pipeline runs for the same requirements document. This allows:
- Tracking edits across versions in Zephyr
- Re-running the pipeline without losing Zephyr links
- Partial updates (only regenerate specific TCs)

---

## What Happens Next

After user approval:
1. Orchestrator updates state with `stage3_output`
2. Only approved TCs are passed to Stage 4 (Automation Generation Agent)
3. Excluded TCs are preserved in the test case pack but not automated
4. Pipeline resumes automatically
