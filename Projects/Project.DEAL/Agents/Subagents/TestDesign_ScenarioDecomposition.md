# Subagent: Test Design — Scenario Decomposition

## Overview

Subagent of the **Test Design Agent** (Stage 2). Breaks complex requirements with multiple overlapping patterns into atomic, independently testable scenarios.

**Parent Agent:** [2_TestDesignAgent.md](../2_TestDesignAgent.md)
**Invocation Trigger:** A functional area has ≥3 patterns detected (e.g., state transitions + authorization + integration)

---

## Purpose

- Decompose complex functional areas into atomic test scenarios
- Prevent test case bloat (one TC testing too many things)
- Ensure each TC has a single, clear objective
- Maintain traceability from atomic TCs back to source requirements

---

## Input

| Input | Source |
|-------|--------|
| Functional area details | `stage1_output.functionalAreas[id]` |
| Detected patterns | `stage1_output.requirementsMap[FA-ID]` |
| All linked elements | State transitions, integrations, auth flows, business rules, user types |

---

## Output

```json
{
  "decomposedScenarios": [
    {
      "parentFunctionalAreaId": "FA-001",
      "scenarioId": "SCN-001",
      "title": "string",
      "objective": "string (single, testable outcome)",
      "testType": "HappyPath | Authorization | Integration | Validation | EdgeCase | UserVariant",
      "linkedRequirements": ["ST-001", "AUTH-001"],
      "priority": "High | Medium | Low",
      "dependencies": ["SCN-002 must run before this"],
      "isAtomicTest": true
    }
  ],
  "decompositionRationale": "string (why this area was decomposed)"
}
```

---

## Decomposition Rules

### Rule 1: One Objective Per TC

Each decomposed scenario tests exactly ONE thing:
- ✅ "Verify that authorization approval changes status to AUTHORIZED"
- ❌ "Verify authorization, T24 integration, and posting restriction removal"

### Rule 2: Pattern-Based Splitting

| If functional area has... | Decompose into... |
|--------------------------|-------------------|
| State transitions + Authorization | Separate TCs for each state path AND each authorization path |
| Authorization + Integration | Separate TCs for auth flow AND integration success/failure |
| Multiple user types + Validation | Separate TCs per user type AND per validation rule |

### Rule 3: Dependency Tracking

If TC-B depends on TC-A completing first (e.g., "approve" requires "create"):
- Document the dependency
- Parent agent orders them correctly in the test pack

### Rule 4: Priority Inheritance

Decomposed TCs inherit the priority ceiling from their functional area:
- High priority area → Individual TCs can be High or Medium
- Medium priority area → Individual TCs can be Medium or Low
- Never promote a TC above its area's ceiling without evidence
