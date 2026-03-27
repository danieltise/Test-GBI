# Subagent: Review — Coverage Check

## Overview

Subagent of the **Review/Critic Agent** (Stage 5). Verifies that every requirement from Stage 1 has at least one test case with proper evidence, and that the traceability matrix is complete.

**Parent Agent:** [5_ReviewCriticAgent.md](../5_ReviewCriticAgent.md)

---

## Purpose

- Verify requirement-to-test traceability completeness
- Check that no test cases are speculative (all have evidence citations)
- Confirm coverage meets threshold (≥90%)
- Identify any orphan test cases (TCs with no linked requirement)
- Identify any orphan requirements (requirements with no TC)

---

## Input

| Input | Source |
|-------|--------|
| Requirements model | `stage1_output` |
| Test cases | `stage2_output.testCases` |
| Traceability matrix | `stage2_output.traceabilityMatrix` |

---

## Output

```json
{
  "coverageResult": {
    "score": 0.95,
    "threshold": 0.90,
    "passed": true
  },
  "issues": [
    {
      "type": "missing_coverage | missing_evidence | orphan_tc | orphan_requirement | duplicate_tc",
      "description": "string",
      "affectedItem": "TC-XXX or FA-XXX",
      "severity": "critical | major | minor"
    }
  ],
  "metrics": {
    "totalRequirements": 0,
    "requirementsWithTests": 0,
    "totalTestCases": 0,
    "testCasesWithEvidence": 0,
    "orphanTestCases": 0,
    "orphanRequirements": 0,
    "duplicateTestCases": 0
  }
}
```

---

## Checks Performed

| Check | Pass Criteria | Severity on Fail |
|-------|--------------|-----------------|
| Every functional area has ≥1 TC | 100% | Critical |
| Every TC has `evidenceCitations` | Non-empty array | Critical |
| No TC has speculative objectives | No "what if", "might", "could" | Major |
| Traceability matrix covers all TCs | Every TC in matrix | Major |
| No duplicate TC objectives | Unique objectives | Minor |
| Priority distribution balanced | High 60-70% | Minor (warning) |
| "NOT Tested" items justified | Has explanation | Minor (warning) |
