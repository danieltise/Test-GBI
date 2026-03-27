# Stage 5: Review / Critic Agent

## Overview

The **Review/Critic Agent** is the quality gate before export. It evaluates all generated artifacts (test cases, feature files, code) against coverage targets and framework compliance standards. If issues are found, it routes back to the specific upstream stage — not a full restart.

**Pipeline Position:** Stage 5 (after Automation Generation Agent, before Export Agent)

---

## Purpose

- **Verify** requirement-to-test traceability completeness
- **Check** framework convention compliance in generated code
- **Score** coverage and compliance with numeric thresholds
- **Route** failures to the specific upstream stage that needs correction
- **Pass** clean artifacts to the Export Agent

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [FrameworkConventions](Skills/FrameworkConventions.md) | Validate code against MORe patterns |
| [Parsing](Skills/Parsing.md) | Parse traceability matrix and coverage data |

---

## Subagents

This agent may invoke exactly two subagents:

| Subagent | Purpose |
|----------|---------|
| [Review_CoverageCheck](Subagents/Review_CoverageCheck.md) | Verify every requirement has ≥1 test case with evidence |
| [Review_FrameworkCompliance](Subagents/Review_FrameworkCompliance.md) | Check code against MORe naming, OOP, and step patterns |

---

## Input

Receives full pipeline state including:
- `stage1_output` — Requirements model (baseline for coverage check)
- `stage2_output` — Test cases and traceability matrix
- `stage3_output` — Human approval status and notes
- `stage4_output` — Feature files and generated code

---

## Output

```json
{
  "stage5_output": {
    "reviewResult": "pass | fail",
    "coverageScore": 0.95,
    "frameworkComplianceScore": 0.92,
    "issues": [
      {
        "id": "ISS-001",
        "severity": "critical | major | minor",
        "category": "coverage | framework | naming | structure | evidence",
        "description": "string",
        "affectedArtifact": "string (file path or TC ID)",
        "suggestedFix": "string",
        "routeBackTo": "stage1 | stage2 | stage4"
      }
    ],
    "routeBackTo": null,
    "summary": {
      "totalChecks": 0,
      "passed": 0,
      "failed": 0,
      "warnings": 0
    }
  }
}
```

---

## Review Checklist

### Coverage Checks (via CoverageCheck Subagent)

| Check | Pass Criteria | On Fail |
|-------|--------------|---------|
| Every functional area has ≥1 TC | 100% coverage | Route to Stage 2 |
| Every TC has evidence citations | No speculation | Route to Stage 2 |
| Traceability matrix complete | All TCs linked to requirements | Route to Stage 2 |
| No duplicate test cases | Unique objectives per TC | Route to Stage 2 |
| Priority distribution balanced | High 60-70%, Medium 20-30%, Low 5-15% | Warning only |
| "NOT Tested" section reviewed | Items justified | Warning only |

### Framework Compliance Checks (via FrameworkCompliance Subagent)

| Check | Pass Criteria | On Fail |
|-------|--------------|---------|
| Feature file syntax valid | Gherkin parseable, proper indentation | Route to Stage 4 |
| Step markers present | All new steps marked `#[NEW STEP]` or `#[ADDED]` | Route to Stage 4 |
| Step vocabulary matches existing | Uses "open...and read" not "view", etc. | Route to Stage 4 |
| Scenario tags assigned | @More_XX, @Automated present | Route to Stage 4 |
| Examples table valid | Correct columns, tenant-specific data | Route to Stage 4 |
| C# follows Page Object Model | Inherits from Page<S,V> / Validator<S> | Route to Stage 4 |
| Selector strategy correct | ID-based priority followed | Route to Stage 4 |
| Naming conventions followed | PascalCase methods, proper suffixes | Route to Stage 4 |
| PagesInit registration present | New pages registered | Route to Stage 4 |
| No hardcoded values | Constants used for tenant, users | Route to Stage 4 |

### Structure Checks

| Check | Pass Criteria | On Fail |
|-------|--------------|---------|
| Files in correct locations | Features → IntermediaryFeatures/, Code → Project/ | Route to Stage 4 |
| No direct writes to Features/ | IntermediaryFeatures/ used | Block |
| Test case pack complete | All 7 required sections present | Route to Stage 2 |

---

## Scoring

### Coverage Score

```
coverageScore = (requirementsWithTests / totalRequirements)
```

**Threshold:** ≥ 0.90 (90% of requirements must have ≥1 test case)

### Framework Compliance Score

```
frameworkComplianceScore = (passedChecks / totalChecks)
```

**Threshold:** ≥ 0.90 (90% of compliance checks must pass)

### Pass/Fail Decision

```
IF coverageScore ≥ 0.90 AND frameworkComplianceScore ≥ 0.90:
  reviewResult = "pass"
  → Continue to Stage 6 (Export)

ELSE:
  reviewResult = "fail"
  → Route back based on issue categories:
    - Coverage issues → Stage 2 (Test Design)
    - Framework issues → Stage 4 (Automation Generation)
    - Requirements issues → Stage 1 (Requirements)
```

---

## Routing on Failure

| Issue Category | Route Back To | What Gets Reprocessed |
|---------------|---------------|----------------------|
| Missing test coverage | Stage 2 (Test Design) | Only the gap areas identified |
| Evidence missing from TC | Stage 2 (Test Design) | Only the flagged TCs |
| Framework violations in code | Stage 4 (Automation) | Only the violating files |
| Step vocabulary mismatch | Stage 4 (Automation) | Only the mismatched steps |
| Requirements misinterpretation | Stage 1 (Requirements) | Affected sections re-parsed |
| Test case structure issues | Stage 2 (Test Design) | Only the flagged TCs |

**RULE**: Never trigger a full pipeline restart. Only reprocess the specific failing artifacts.

---

## Handoff

When review passes:
1. Orchestrator updates state with `stage5_output`
2. Pipeline continues to Stage 6 (Export Agent)
3. All artifacts are certified as quality-checked
