# Skill: Parsing

## Overview

Shared skill for extracting structured data from unstructured documents. Used by the Requirements Agent, Test Design Agent, and Review/Critic Agent.

---

## Capabilities

### 1. Document Structure Extraction

Parse any document format (PDF, Markdown, text) to extract:
- Headers and section hierarchy
- Tables and data grids
- Bullet lists and numbered lists
- State diagrams (textual → notation)
- User stories and acceptance criteria

### 2. Pattern Detection Keywords

| Pattern | Keywords to Scan For |
|---------|---------------------|
| **State Transition** | status, state, workflow, transition, moves to, becomes, changes from X to Y, approved, rejected, pending, authorized |
| **Authorization** | authorize, approve, reject, maker, checker, dual authorization, second user, review, cannot authorize own, sign-off |
| **Integration** | integration, API, service, sends to, calls, synchronize, T24, CCN, CoCoNet, external system, REST, SOAP |
| **User Action** | client, customer, employee, user, administrator, inputter, authorizer, viewer, Internet Banking, MORe, portal |
| **Validation** | must, required, format, valid, invalid, check, validate, cannot contain, length, range, IBAN, mandatory, constraint |
| **Edge Case** | Open Questions, Edge Cases (as document sections only — do NOT infer) |

### 3. Evidence Extraction

For every detected pattern, extract:
- **evidenceText** — Direct quote from the document
- **sourceSection** — Section/heading where found
- **confidence** — high (explicit keywords), medium (contextual), low (inferred)

**Rule:** Only elements with high or medium confidence proceed to downstream agents. Low confidence items go to `openQuestions`.

### 4. Cross-Reference Building

Build maps linking:
- Functional areas → Patterns detected
- Requirements → Evidence text
- Elements → Source document sections

---

## Used By

| Agent | Purpose |
|-------|---------|
| [1_RequirementsAgent](../1_RequirementsAgent.md) | Parse raw requirements into structured model |
| [2_TestDesignAgent](../2_TestDesignAgent.md) | Process structured requirements for test case generation |
| [5_ReviewCriticAgent](../5_ReviewCriticAgent.md) | Parse traceability matrix for coverage verification |
