# Stage 1: Requirements Agent

## Overview

The **Requirements Agent** is the first stage in the pipeline. It takes raw requirement documents as input and produces a structured, machine-readable requirements model. It does NOT generate test cases — that is the Test Design Agent's job.

**Pipeline Position:** Stage 1 (after Orchestrator, before Test Design Agent)

---

## Purpose

- **Parse** any requirement document (PDF, markdown, text) into structured output
- **Extract** functional areas, state transitions, integrations, authorization flows, business rules, user types
- **Classify** each extracted element using pattern recognition
- **Validate** completeness — flag missing or ambiguous sections
- **Output** a structured requirements model for downstream agents

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [Parsing](Skills/Parsing.md) | Extract structure from unstructured documents |

---

## Input

| Input | Format | Required |
|-------|--------|----------|
| Requirements Document | PDF, Markdown, or text | **Yes** |
| Project Name | String | Optional |
| Region | NL, DE, Both | Optional |
| Existing Feature Files | .feature file paths | Optional (passed through to Test Design) |

---

## Output

The Requirements Agent produces `stage1_output` in the pipeline state object:

```json
{
  "stage1_output": {
    "documentMetadata": {
      "title": "string",
      "version": "string",
      "source": "path/to/document",
      "parsedDate": "ISO date",
      "totalSections": 0
    },
    
    "functionalAreas": [
      {
        "id": "FA-001",
        "name": "string",
        "description": "string",
        "sourceSection": "string (section header from document)",
        "crudOperations": ["Create", "Read", "Update", "Delete"],
        "evidenceText": "quoted text from requirements"
      }
    ],

    "stateTransitions": [
      {
        "id": "ST-001",
        "entity": "string (e.g. Nominated Account, Application)",
        "fromState": "string",
        "toState": "string",
        "trigger": "string (user action, system event, time)",
        "conditions": "string",
        "isReversible": true,
        "functionalAreaId": "FA-001",
        "evidenceText": "quoted text from requirements"
      }
    ],

    "integrations": [
      {
        "id": "INT-001",
        "sourceSystem": "string (e.g. DEAL, Internet Banking)",
        "targetSystem": "string (e.g. T24, CCN, CoCoNet)",
        "direction": "inbound | outbound | bidirectional",
        "trigger": "string",
        "dataExchanged": "string",
        "successBehavior": "string",
        "failureBehavior": "string",
        "functionalAreaId": "FA-001",
        "evidenceText": "quoted text from requirements"
      }
    ],

    "authorizationFlows": [
      {
        "id": "AUTH-001",
        "operation": "string",
        "makerRole": "string",
        "checkerRole": "string",
        "sameUserBlocked": true,
        "approvalLevels": 1,
        "approvalBehavior": "string",
        "rejectionBehavior": "string",
        "functionalAreaId": "FA-001",
        "evidenceText": "quoted text from requirements"
      }
    ],

    "businessRules": [
      {
        "id": "BR-001",
        "type": "format_validation | business_constraint | conditional_logic | mandatory_field | cross_field",
        "description": "string",
        "field": "string (if field-specific)",
        "rule": "string (the actual rule)",
        "errorBehavior": "string (what happens on violation)",
        "functionalAreaId": "FA-001",
        "evidenceText": "quoted text from requirements"
      }
    ],

    "userTypes": [
      {
        "id": "UT-001",
        "role": "string (Client, Employee, Inputter, Authorizer, Viewer)",
        "entryPoint": "string (Internet Banking, DEAL, API)",
        "permissions": ["string"],
        "functionalAreaId": "FA-001",
        "evidenceText": "quoted text from requirements"
      }
    ],

    "openQuestions": [
      {
        "id": "OQ-001",
        "question": "string",
        "context": "string",
        "sourceSection": "string",
        "impact": "high | medium | low"
      }
    ],

    "requirementsMap": {
      "FA-001": {
        "stateTransitions": ["ST-001", "ST-002"],
        "integrations": ["INT-001"],
        "authorizationFlows": ["AUTH-001"],
        "businessRules": ["BR-001", "BR-002"],
        "userTypes": ["UT-001", "UT-002"]
      }
    },

    "completenessCheck": {
      "functionalAreasFound": 0,
      "stateTransitionsFound": 0,
      "integrationsFound": 0,
      "authorizationFlowsFound": 0,
      "businessRulesFound": 0,
      "userTypesFound": 0,
      "openQuestionsFound": 0,
      "warnings": ["string"]
    }
  }
}
```

---

## Extraction Algorithm

```
1. PARSE DOCUMENT STRUCTURE
   ═══════════════════════════════════════════════════════════════
   - Identify document sections by headers/formatting
   - Extract user stories, use cases, or functional descriptions
   - Parse tables, diagrams, state machines if present
   - Extract glossary/definitions for domain terms

2. EXTRACT FUNCTIONAL AREAS
   ═══════════════════════════════════════════════════════════════
   For each major section/header:
     - Assign FA-### ID
     - Extract name and description
     - Identify CRUD operations described
     - Quote evidence text from source

3. DETECT PATTERNS (using Parsing Skill)
   ═══════════════════════════════════════════════════════════════
   
   3.1 State Transition Scan
       Keywords: status, state, workflow, transition, moves to, becomes, 
                 changes from X to Y, approved, rejected, pending
       IF found:
         - Extract from/to states
         - Identify trigger
         - Determine reversibility
         - Link to functional area
         - Quote evidence

   3.2 Authorization Scan
       Keywords: authorize, approve, reject, maker, checker, dual authorization,
                 second user, review, cannot authorize own
       IF found:
         - Extract maker/checker roles
         - Determine same-user blocking
         - Document approval/rejection behavior
         - Link to functional area
         - Quote evidence

   3.3 Integration Scan
       Keywords: integration, API, service, sends to, calls, synchronize,
                 T24, CCN, CoCoNet, external system
       IF found:
         - Extract source/target systems
         - Determine direction and trigger
         - Document success/failure behavior
         - Link to functional area
         - Quote evidence

   3.4 User Type Scan
       Keywords: client, customer, employee, user, administrator, inputter,
                 authorizer, viewer, Internet Banking, DEAL, portal
       IF found:
         - Extract role and entry point
         - List permissions mentioned
         - Link to functional area
         - Quote evidence

   3.5 Business Rule Scan
       Keywords: must, required, format, valid, invalid, check, validate,
                 cannot contain, length, range, IBAN, mandatory, constraint
       IF found:
         - Classify rule type
         - Extract field and rule description
         - Document error behavior
         - Link to functional area
         - Quote evidence

   3.6 Open Questions Scan
       - Flag ambiguous statements
       - Note scenarios without defined behavior
       - Identify conflicting information
       - Document assumptions that need validation

4. BUILD REQUIREMENTS MAP
   ═══════════════════════════════════════════════════════════════
   For each functional area:
     - Link all detected patterns (state transitions, integrations, etc.)
     - Create cross-reference map

5. COMPLETENESS CHECK
   ═══════════════════════════════════════════════════════════════
   - Count elements per category
   - Generate warnings for:
     * Functional areas with no patterns detected
     * State transitions without clear triggers
     * Integrations without failure behavior documented
     * Authorization flows without rejection path
     * Business rules without error behavior
   
6. OUTPUT
   ═══════════════════════════════════════════════════════════════
   - Populate stage1_output in pipeline state
   - Report summary to Orchestrator
```

---

## Requirements Analysis Checklist

The agent applies this checklist to every requirements document:

### Document Overview
- [ ] Document title and version identified
- [ ] Source system/project determined
- [ ] Related documents referenced

### Functional Analysis
- [ ] All functional areas extracted (headers/sections)
- [ ] User roles identified (Client, Employee, Admin, System)
- [ ] User actions cataloged (View, Create, Update, Delete, Approve, Reject)
- [ ] System states listed (PENDING, AUTHORIZED, REJECTED, etc.)
- [ ] State transitions mapped (from → to, with triggers)

### Authorization Analysis
- [ ] Authorization requirements identified
- [ ] Maker-checker patterns documented
- [ ] Same-user blocking rules found
- [ ] Multiple approval levels noted
- [ ] Rejection behavior documented

### Integration Analysis
- [ ] External systems listed
- [ ] Integration direction noted (inbound, outbound, bidirectional)
- [ ] Triggers identified (real-time, batch, event-driven)
- [ ] Success/failure behavior documented
- [ ] Data payloads described

### Business Rules
- [ ] Format validations extracted (IBAN, email, phone, date)
- [ ] Field constraints documented (mandatory, length, range)
- [ ] Cross-field validations found
- [ ] Conditional logic rules extracted
- [ ] Error messages/behaviors noted

### Regional Analysis
- [ ] Regions in scope identified
- [ ] Region-specific behaviors flagged
- [ ] Region-specific data formats noted
- [ ] Regulatory differences documented

---

## Evidence Rule (CRITICAL)

Every extracted element MUST include `evidenceText` — a direct quote or reference from the requirements document.

**DO NOT** infer or speculate about requirements not explicitly stated.

If something is implied but not stated:
- Add it to `openQuestions` with impact assessment
- Do NOT add it to functional areas, state transitions, etc.

---

## Handoff to Test Design Agent

When extraction is complete, the Orchestrator:
1. Validates `stage1_output` has ≥1 functional area
2. Checks completeness warnings
3. Passes full state object to Test Design Agent (Stage 2)
