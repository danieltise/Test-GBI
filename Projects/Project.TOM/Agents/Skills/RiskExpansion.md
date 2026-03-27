# Skill: Risk Expansion

## Overview

Shared skill for expanding patterns into risk-weighted test scenarios. Used by the Test Design Agent to determine which test types to generate and how to prioritize them.

---

## Capabilities

### 1. Pattern-to-Test Expansion Rules

| Pattern Detected | Tests to Generate | Priority Logic |
|-----------------|-------------------|----------------|
| **State Transition** | Happy path (normal flow), Rejection path (revert), Cancellation path (if documented) | Happy path → High, Rejection → High, Cancel → Medium |
| **Authorization** | Approval flow, Rejection flow, Same-user blocking | All → High (security controls) |
| **Integration** | Success scenario, Failure scenario (if documented), Timeout (if documented) | Success → High, Failure → Medium, Timeout → Medium |
| **User Action Variants** | One TC per user type with different workflow | Primary user → High, Secondary → Medium |
| **Validation Rules** | Positive test (valid input), Negative test (invalid input) | Both → Medium |
| **Edge Cases** | Only explicitly documented scenarios | High if financial/security, else Medium/Low |

### 2. Priority Assignment Rules

**High Priority** (60-70% of total):
- Core happy paths (primary user journeys)
- Critical authorization flows (security controls, maker-checker)
- Key integrations (primary system-to-system data flows)
- Regulatory/compliance requirements
- Security controls (authentication, authorization)
- Data integrity tests
- Financial transaction tests

**Medium Priority** (20-30% of total):
- Alternative paths
- Task management functionality
- Secondary validations
- Edge cases with potential business impact
- Integration failure handling

**Low Priority** (5-15% of total):
- UI variations
- Default value checks
- Non-critical edge cases
- Reporting/display variations

### 3. Risk-Based Expansion

When a functional area has multiple patterns, expand systematically:

```
IF (stateTransition AND authorization):
  Generate:
    1. Happy path through all states (High)
    2. Rejection reverting state (High)
    3. Same-user blocking (High)
    4. Authorization with state verification (High)
  Total: 4 TCs minimum

IF (authorization AND integration):
  Generate:
    1. Approve and verify integration call (High)
    2. Reject and verify no integration call (High)
    3. Integration success behavior (High)
    4. Integration failure handling (Medium) — only if documented
  Total: 3-4 TCs minimum

IF (userVariants AND validation):
  Generate:
    1. Happy path per user type (High for primary, Medium for secondary)
    2. Validation per rule (Medium each)
  Total: userTypes + validationRules TCs
```

### 4. Coverage Minimum Rules

Per functional area, generate at minimum:
1. **Happy Path** (1) — Always
2. **Authorization Flows** (2-3) — If authorization detected
3. **Integration Tests** (1-2) — If integration detected AND behavior documented
4. **Validation Tests** (1-2) — If validation rules detected
5. **Edge Cases** (0-2) — Only from explicit documentation

### 5. Speculation Prevention

**CRITICAL:** Risk expansion only generates tests for documented scenarios.

| Allowed | NOT Allowed |
|---------|-------------|
| State transitions explicitly shown in requirements | Inferred state transitions |
| Integration failures with documented error handling | Speculated timeout scenarios |
| Explicitly documented edge cases | "What if" scenarios |
| Business rules stated in requirements | Common testing patterns not in requirements |

---

## Used By

| Agent | Purpose |
|-------|---------|
| [2_TestDesignAgent](../2_TestDesignAgent.md) | Determine which test types to generate and their priorities |
