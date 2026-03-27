# Stage 6: Export Agent

## Overview

The **Export Agent** is the final stage in the pipeline. It formats and packages all certified artifacts into user-requested output formats. It is a presentation-only agent — it does NOT modify test logic or code.

**Pipeline Position:** Stage 6 (final stage, after Review/Critic Agent)

---

## Purpose

- **Format** final artifacts in requested output formats (Markdown, CSV, Feature files)
- **Package** deliverables for the user
- **Present** summary of the complete pipeline run
- **Optionally** generate Zephyr-ready CSV for bulk import

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [Formatting](Skills/Formatting.md) | Output formatting and structure |

---

## Input

Receives full pipeline state with all stage outputs certified by Review/Critic Agent.

---

## Output Formats

### 1. Test Case Pack (Markdown) — Already exists from Stage 2

Location: `Intermediary Testcases/{name}_TestCases.md`

No reformatting needed — this was already produced in Zephyr-friendly format.

### 2. Zephyr CSV Export (On Request)

```csv
TestCaseID,Summary,Preconditions,TestSteps,ExpectedResult,Priority,Labels,Component,LinkedRequirements,Region,Status
TC-001,"View Account Details (NL)","User logged in; Account exists","1. Navigate to Accounts\n2. Select account\n3. View details","Account details displayed correctly",High,"Regression,Automated","Account View","FA-001,ST-001",NL,Draft
```

Location: `Intermediary Testcases/{name}_Zephyr.csv`

### 3. Feature Files — Already exist from Stage 4

Location: `IntermediaryFeatures/{name}.feature`

### 4. Pipeline Summary Report

```markdown
# Pipeline Run Summary

| Stage | Status | Duration | Artifacts |
|-------|--------|----------|-----------|
| 1. Requirements | ✅ Complete | - | {N} functional areas, {N} patterns |
| 2. Test Design | ✅ Complete | - | {N} test cases generated |
| 3. Human Gate | ✅ Approved | - | {N} TCs approved, {N} excluded |
| 4. Automation | ✅ Complete | - | {N} feature files, {N} code files |
| 5. Review | ✅ Passed | - | Coverage: {X}%, Compliance: {X}% |
| 6. Export | ✅ Complete | - | {formats exported} |

## Coverage Summary
- Total Test Cases: {N}
- By Priority: High ({N}), Medium ({N}), Low ({N})
- By Region: NL ({N}), DE ({N}), Both ({N})
- Requirements Coverage: {X}%

## Generated Artifacts
- Test Case Pack: {path}
- Feature Files: {paths}
- Code Files: {paths}
- Zephyr CSV: {path} (if requested)

## New Steps Requiring Implementation
{list of #[NEW STEP] markers with locations}

## TODO Items
{list of TODO placeholders in generated code}
```

---

## State Object Update

```json
{
  "stage6_output": {
    "exportedFiles": [
      "Intermediary Testcases/{name}_TestCases.md",
      "Intermediary Testcases/{name}_Zephyr.csv",
      "IntermediaryFeatures/{name}.feature"
    ],
    "formats": ["markdown", "csv", "feature"],
    "pipelineSummary": "string (markdown report)",
    "completedAt": "ISO date"
  }
}
```

---

## Early Invocation

The Export Agent can be invoked early (before Stage 4) specifically for Zephyr CSV export, when the user needs test cases in CSV before automation begins. This is triggered at the Human Extraction Gate:

```
"Export test cases as CSV for Zephyr import"
```

In this case, only the CSV export runs — the pipeline does NOT advance past Stage 3.

---

## RULE: No Logic Changes

The Export Agent MUST NOT:
- Modify test case logic or steps
- Change test case priorities
- Add or remove test cases
- Modify generated code
- Alter feature file content

It is strictly a formatting and packaging agent.
