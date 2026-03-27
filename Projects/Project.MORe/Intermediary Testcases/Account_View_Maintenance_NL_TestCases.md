# Account View & Maintenance - NL Test Cases

**Document Purpose**: Comprehensive test cases for Account View & Maintenance functionality in MORe NL, covering account viewing, nominated account management, posting restrictions, and account type changes.

**Scope**: Netherlands (NL) implementation based on AMNL requirements  
**Total Test Cases**: 27  
**Generated**: 2026-02-10

---

## Scenario-Thinking Patterns Identified

### 1. State Transitions
Account nominated account management follows explicit state machine:
- `TO BE UPDATED` → `TO BE AUTHORIZED` → (Name Check Path) → `NAMECHECK TO BE AUTHORIZED` → `AUTHORIZED`
- Alternative paths: Rejection returns to previous states, restoration of old values
- Removal flow: `TO BE UPDATED` → `TO BE AUTHORIZED` → `AUTHORIZED` (or `TO BE UPDATED` if rejected)

### 2. Authorization (Maker-Checker Pattern)
Dual authorization required for:
- **Nominated account changes** (Internet Banking → MidOffice authorization)
- **Posting restriction updates** (MORe employee → second user approval)
- **Account type/relation changes** (MORe user → second user approval)
- **Nominated account removal via MORe** (employee → second user approval)

### 3. Integration Points
Multiple integrations documented:
- **T24 NL**: View account data, set/remove posting restrictions, update/revert nominated accounts
- **CoCoNet API**: Receive nominated account changes from Internet Banking
- **CCN**: Send 1-cent transfer alerts, confirmation/rejection alerts for changes

### 4. User Action Variants
Different workflows based on entry point:
- **Internet Banking** (Client): Automated flow, API-driven, alerts sent via CCN
- **MORe** (Employee): Manual operation, dual authorization required in system
- **Online (CCN)** (Client): Requests arrive pre-authorized, status `TO BE AUTHORIZED`

### 5. Edge Cases (EXCLUDED)
Speculative edge cases NOT documented in requirements therefore EXCLUDED:
- Concurrent modification attempts (not addressed in requirements)
- Request processing during system failures (not documented)
- Timeout scenarios (not specified)
- Data sync issues between systems (not mentioned)

**Open Question** identified: "What happens if another change is requested while one is still pending?" → Generated TC to document this scenario.

### 6. Validation Rules
Business rules and constraints:
- **Posting Restriction 12**: Must be set when account in change process
- **Name Check**: Required after nominated account change authorization
- **Gender-based salutation**: Male/Female in alert messages
- **1-cent transfer**: Verification requirement for new nominated account
- **Account type transitions**: Specific valid combinations (e.g., Joint → Single)

---

## Test Case Coverage

### Functional Area 1: View Account

#### TC-001: View Account Details - Basic Happy Path
- **Objective**: Verify that MORe displays account details retrieved from T24 NL
- **Preconditions**: 
  - User is logged into MORe
  - User has access to view account details
  - Account exists in T24 NL
- **Steps**:
  1. Select account from list
  2. View account details page
  3. Verify all sections load
- **Expected Result**: 
  - General information displays correctly
  - Transactions display correctly
  - Connected Term Deposits display correctly
  - All data matches T24 source
- **Related Requirements**: AMNL-001
- **Priority**: High
- **Region**: NL
- **Notes**: Core viewing functionality per AMNL-001 (T24 NL service integration)

#### TC-002: View Account - T24 Integration Success
- **Objective**: Verify T24 NL service retrieves correct data for account
- **Preconditions**: 
  - Account linked to person in system
  - T24 NL service is operational
- **Steps**:
  1. Request account data in MORe
  2. System calls T24 NL service
  3. Receive response with account details
- **Expected Result**: 
  - T24 responds within acceptable timeframe
  - Data includes general information, transactions, term deposits
  - No data corruption or missing fields
- **Related Requirements**: AMNL-001
- **Priority**: High
- **Region**: NL
- **Notes**: Validates T24 NL integration for data retrieval

### Functional Area 2: Add/Change Nominated Account via Internet Banking (Happy Path)

#### TC-003: Add Nominated Account via Internet Banking - Full Happy Path
- **Objective**: Verify complete flow of adding nominated account from Internet Banking through authorization
- **Preconditions**: 
  - Client logged into Internet Banking
  - Account exists in system
  - New nominated account details valid
- **Steps**:
  1. Client opens Account Settings in Internet Banking
  2. Client enters new nominated account details
  3. Client clicks Save
  4. System sends change via CoCoNet API to MORe (AMNL-002)
  5. MORe receives request and sets posting restriction 12 (AMNL-003)
  6. MORe creates authorization task
  7. MidOffice user receives authorization task (AMNL-004)
  8. MidOffice user authorizes change
  9. CCN sends 1-cent transfer alert to client (AMNL-005)
- **Expected Result**: 
  - Change request queued in MORe
  - Posting restriction 12 set in T24
  - Task created with status `TO BE AUTHORIZED`
  - Task assigned to MidOffice
  - Client receives 1-cent verification alert
- **Related Requirements**: AMNL-002, AMNL-003, AMNL-004, AMNL-005
- **Priority**: High
- **Region**: NL
- **Notes**: Core user flow for Internet Banking nominated account changes

#### TC-004: Nominated Account Change - Task Details Display
- **Objective**: Verify authorization task displays correct nominated account details
- **Preconditions**: 
  - Nominated account change request created and awaiting authorization
  - Task visible to MidOffice user
- **Steps**:
  1. MidOffice user opens task
  2. Verify all displayed fields and values
- **Expected Result**: 
  - Task name: "Authorize Nominated Account Change"
  - Task category: "Nominated Account"
  - Task assigned to: MidOffice
  - Priority: Medium
  - Status: Not started
  - Start date: Creation date
  - Due date: Not set
  - Created by: Initiating user
  - Old nominated account displayed
  - New nominated account displayed
- **Related Requirements**: AMNL-003, AMNL-004
- **Priority**: High
- **Region**: NL
- **Notes**: Validates task creation and fields per specification

#### TC-005: Authorize Nominated Account Change - MidOffice Authorization
- **Objective**: Verify MidOffice user can authorize nominated account change
- **Preconditions**: 
  - Authorization task is available
  - User has MidOffice authorization role
  - Status is `TO BE AUTHORIZED`
- **Steps**:
  1. MidOffice user opens task
  2. MidOffice user clicks Authorize
  3. System updates status and sends to name check process
- **Expected Result**: 
  - Status changes to `NAMECHECK TO BE AUTHORIZED`
  - Name check task created
  - Old value preserved for potential rejection
- **Related Requirements**: AMNL-004, AMNL-006
- **Priority**: High
- **Region**: NL
- **Notes**: Second authorization point in flow

#### TC-006: Named Account Alert - Gender-Based Salutation (Male/Female)
- **Objective**: Verify client receives alert with correct gender-based salutation
- **Preconditions**: 
  - Client gender recorded as Male or Female
  - Nominated account change authorized
- **Steps**:
  1. Matching triggered after authorization
  2. Alert sent via CCN
- **Expected Result**: 
  - Male salutation: "Geachte heer [Lastname]"
  - Female salutation: "Geachte mevrouw [Lastname]"
  - Alert requests €0.01 transfer
  - Alert includes new nominated account details
- **Related Requirements**: AMNL-005
- **Priority**: Medium
- **Region**: NL
- **Notes**: Parametrized for Male/Female

#### TC-007: Posting Restriction 12 - Set During Change Process
- **Objective**: Verify posting restriction 12 is properly set during nominated account change
- **Preconditions**: 
  - Change request received from Internet Banking
  - Account status `TO BE UPDATED` or in authorization
- **Steps**:
  1. System receives change request
  2. System calls T24 to set posting restriction 12
  3. Verify restriction in T24
- **Expected Result**: 
  - Posting restriction 12 set in T24 NL
  - Restricts debits from counteraccount
  - Prevents other account operations during change
- **Related Requirements**: AMNL-003
- **Priority**: High
- **Region**: NL
- **Notes**: Critical control to prevent account manipulation during change

---

### Functional Area 3: Name Check Process

#### TC-008: Name Check - Approved Path (Complete Flow)
- **Objective**: Verify name check approval completes the nominated account change successfully
- **Preconditions**: 
  - Nominated account authorized and in `NAMECHECK TO BE AUTHORIZED` status
  - Name check performed
  - Name check approves the account
- **Steps**:
  1. Name check task completed with approval
  2. System updates status to `AUTHORIZED`
  3. T24 posting restriction removed (AMNL-012)
  4. Client receives confirmation alert (AMNL-011)
- **Expected Result**: 
  - Account status: `AUTHORIZED`
  - Posting restriction 12 removed from T24
  - Client receives confirmation alert
  - New nominated account active in system
- **Related Requirements**: AMNL-006, AMNL-011, AMNL-012
- **Priority**: High
- **Region**: NL
- **Notes**: Successful completion of name check - happy path

#### TC-009: Name Check - Rejected Path (Revert Changes)
- **Objective**: Verify name check rejection reverts to old nominated account
- **Preconditions**: 
  - Nominated account authorized and in `NAMECHECK TO BE AUTHORIZED` status
  - Name check performed and rejects account
- **Steps**:
  1. Name check task completed with rejection
  2. System reverts to old (previous) nominated account
  3. Status changes to `AUTHORIZED`
  4. Posting restriction removed (AMNL-010)
  5. Client receives rejection alert (AMNL-013)
- **Expected Result**: 
  - Account status: `AUTHORIZED`
  - Old nominated account restored
  - New nominated account discarded
  - Posting restriction 12 removed
  - Client receives rejection alert
- **Related Requirements**: AMNL-006, AMNL-010, AMNL-013
- **Priority**: High
- **Region**: NL
- **Notes**: Rejection path - validates rollback behavior

---

### Functional Area 4: Remove Nominated Account via Internet Banking

#### TC-010: Remove Nominated Account via Internet Banking - Happy Path
- **Objective**: Verify complete removal flow of nominated account from Internet Banking
- **Preconditions**: 
  - Client logged into Internet Banking
  - Account has active nominated account
  - Removal is valid (no conflicting operations)
- **Steps**:
  1. Client opens Account Settings
  2. Client removes nominated account
  3. Client clicks Save
  4. System sends removal via CoCoNet API to MORe (AMNL-002)
  5. MORe receives removal request
  6. Account status becomes `TO BE UPDATED`
  7. User sends for authorization
  8. Status changes to `TO BE AUTHORIZED`
  9. User authorizes removal
  10. T24 updates to remove nominated account (AMNL-005)
  11. Status becomes `AUTHORIZED`
  12. Client receives confirmation alert
- **Expected Result**: 
  - Removal request processed
  - Status flows: `TO BE UPDATED` → `TO BE AUTHORIZED` → `AUTHORIZED`
  - T24 UpdateCounterAccount called with removal
  - Client receives confirmation alert via CCN
  - Nominated account no longer active
- **Related Requirements**: AMNL-002, AMNL-005
- **Priority**: High
- **Region**: NL
- **Notes**: Internet Banking removal path per specification

#### TC-011: Remove Nominated Account via MORe - Dual Authorization
- **Objective**: Verify removal of nominated account via MORe requires dual authorization
- **Preconditions**: 
  - MORe user (Retail NL employee) has access
  - Account has active nominated account
  - Second user available for authorization
- **Steps**:
  1. Employee opens account in MORe
  2. Employee removes nominated account
  3. Status changes to `TO BE UPDATED`
  4. Employee sends for authorization
  5. Status changes to `TO BE AUTHORIZED`
  6. Second user authorizes removal (dual authorization per AMNL)
  7. T24 UpdateCounterAccount called to remove account
  8. Status changes to `AUTHORIZED`
  9. Client receives confirmation alert
- **Expected Result**: 
  - Second authorization required (dual auth enforced)
  - Status transitions correct
  - T24 removal processed
  - Alert sent to client
  - Nominated account removed successfully
- **Related Requirements**: AMNL-002, AMNL-005
- **Priority**: High
- **Region**: NL
- **Notes**: MORe removal requires second user approval

---

### Functional Area 5: Posting Restrictions (MORe Only)

#### TC-012: Update Posting Restriction - Happy Path
- **Objective**: Verify employee can update posting restrictions with dual authorization
- **Preconditions**: 
  - MORe user has access to posting restriction settings
  - Account is in `AUTHORIZED` status
  - New restriction is valid
  - Second user available
- **Steps**:
  1. MORe user selects account
  2. MORe user updates posting restriction
  3. Status changes to `TO BE AUTHORIZED`
  4. Second user authorizes change
  5. Change sent to T24
  6. Status becomes `AUTHORIZED`
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - New posting restriction active in T24
  - Change recorded in audit log
- **Related Requirements**: AMNL-007 (Implied posting restriction change flow)
- **Priority**: High
- **Region**: NL
- **Notes**: Dual authorization required for posting restriction changes

#### TC-013: Update Posting Restriction - Rejection Reverts Original
- **Objective**: Verify rejected posting restriction update reverts to original value
- **Preconditions**: 
  - Change request in `TO BE AUTHORIZED` status
  - Second user rejects the change
- **Steps**:
  1. Second user rejects posting restriction change
  2. Status reverts to `AUTHORIZED`
  3. Posting restriction reverted to original value
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - Original posting restriction restored
  - Change rejected and not sent to T24
- **Related Requirements**: AMNL-007 (Implied)
- **Priority**: Medium
- **Region**: NL
- **Notes**: Rejection reverts to pre-change state

---

### Functional Area 6: Account Type & Relations Changes

#### TC-014: Change Account Type - Joint to Single (Death Scenario)
- **Objective**: Verify account type can be changed from Joint to Single
- **Preconditions**: 
  - Account currently has Joint account type
  - One account holder deceased
  - MORe user has access
- **Steps**:
  1. MORe user updates account type from Joint to Single
  2. Status changes to `TO BE UPDATED`
  3. Sends for authorization
  4. Status changes to `TO BE AUTHORIZED`
  5. Second user authorizes change
  6. Changes sent to T24 NL (AMNL-012)
  7. Status becomes `AUTHORIZED`
- **Expected Result**: 
  - Account type: Single
  - Status: `AUTHORIZED`
  - T24 updated with new account type
- **Related Requirements**: AMNL-008, AMNL-012
- **Priority**: High
- **Region**: NL
- **Notes**: Handles account holder death scenario

#### TC-015: Update Account Relations - Add POA (Power of Attorney)
- **Objective**: Verify Power of Attorney can be added to account relations
- **Preconditions**: 
  - Account exists with valid relations
  - POA authorization document on file
  - MORe user has access
- **Steps**:
  1. MORe user opens account relations
  2. MORe user adds POA
  3. Status changes to `TO BE UPDATED`
  4. Sends for authorization
  5. Second user authorizes
  6. Changes sent to T24 NL
  7. Status becomes `AUTHORIZED`
- **Expected Result**: 
  - POA added to account relations
  - Status: `AUTHORIZED`
  - T24 updated with new relation
- **Related Requirements**: AMNL-008
- **Priority**: Medium
- **Region**: NL
- **Notes**: Manages account relations updates

#### TC-016: Update Account Relations - Remove POA
- **Objective**: Verify Power of Attorney can be removed from account relations
- **Preconditions**: 
  - Account has active POA relation
  - MORe user authorized to make change
  - Second user available
- **Steps**:
  1. MORe user opens account relations
  2. MORe user removes POA
  3. Status changes to `TO BE UPDATED`
  4. Sends for authorization
  5. Second user authorizes removal
  6. Changes sent to T24 NL
  7. Status becomes `AUTHORIZED`
- **Expected Result**: 
  - POA removed from relations
  - Status: `AUTHORIZED`
  - T24 updated to remove relation
- **Related Requirements**: AMNL-008
- **Priority**: Medium
- **Region**: NL
- **Notes**: Removes account relation

#### TC-017: Account Relations - Second Account Holder Becomes Main
- **Objective**: Verify second account holder can be promoted to main account holder
- **Preconditions**: 
  - Account has two account holders
  - Second holder ready to become main
  - MORe user has access
- **Steps**:
  1. MORe user updates account holder relations
  2. Second holder designated as main holder
  3. Status changes to `TO BE UPDATED`
  4. Sends for authorization
  5. Second user authorizes
  6. Changes sent to T24 NL (AMNL-012)
  7. Status becomes `AUTHORIZED`
- **Expected Result**: 
  - Second holder becomes main account holder
  - First holder becomes secondary holder
  - Status: `AUTHORIZED`
  - T24 updated with new holder hierarchy
- **Related Requirements**: AMNL-009, AMNL-012
- **Priority**: Medium
- **Region**: NL
- **Notes**: Handles account holder role changes

#### TC-018: Change Account Type Rejection - Revert to Original Type
- **Objective**: Verify rejected account type change reverts to original type
- **Preconditions**: 
  - Change request in `TO BE AUTHORIZED` status
  - Second user rejects the change
- **Steps**:
  1. Second user rejects account type change
  2. Status reverts to `AUTHORIZED`
  3. Account type reverted to original value
- **Expected Result**: 
  - Account type: Original (pre-change)
  - Status: `AUTHORIZED`
  - Change not sent to T24
- **Related Requirements**: AMNL-008
- **Priority**: Medium
- **Region**: NL
- **Notes**: Validates rejection rollback behavior

---

### Functional Area 7: Online (CCN) Initiated Changes

#### TC-019: Nominated Account Change from Online (CCN) - Pre-Authorized
- **Objective**: Verify changes from Online (CCN) arrive with pre-authorization status
- **Preconditions**: 
  - Request comes through Online channel (CCN)
  - Client authenticated at online banking
  - Nominated account details valid
- **Steps**:
  1. Online channel sends change to MORe
  2. System receives request with CCN authorization marker
  3. Status set to `TO BE AUTHORIZED` directly (not `TO BE UPDATED`)
  4. T24 posting restriction 12 set (AMNL-003)
  5. Name check process initiated (AMNL-006)
- **Expected Result**: 
  - Status: `TO BE AUTHORIZED` (skips `TO BE UPDATED`)
  - No additional MORe authorization needed from start
  - T24 restriction set
  - Name check triggered
  - Client receives 1-cent alert
- **Related Requirements**: AMNL-003
- **Priority**: High
- **Region**: NL
- **Notes**: Online channel requests arrive pre-authorized per specification

---

### Functional Area 8: Open Questions & Pending Clarifications

#### TC-020: Multiple Changes Pending - Open Question Behavior
- **Objective**: Document and test behavior when requesting change while one change is pending
- **Preconditions**: 
  - First nominated account change in progress (status `TO BE AUTHORIZED` or name check)
  - Second change request attempted before first completes
- **Steps**:
  1. First change sent for authorization
  2. Before authorization completes, client/employee requests second change
  3. System receives second request
  4. Verify system behavior (acceptance, blocking, or queuing)
- **Expected Result**: 
  - **PENDING CLARIFICATION**: Behavior not specified in requirements
  - System either: (a) blocks second request, (b) queues for later, or (c) replaces first request
  - Status documented for stakeholder decision
- **Related Requirements**: Open Question
- **Priority**: Medium
- **Region**: NL
- **Notes**: Open Question from AMNL requirements - needs business clarification

---

### Functional Area 9: CCN Alert Delivery

#### TC-021: 1-Cent Transfer Alert - Delivery Confirmation
- **Objective**: Verify 1-cent transfer alert is delivered to client
- **Preconditions**: 
  - Nominated account change authorized
  - Client email/phone on file
  - CCN service operational
- **Steps**:
  1. Authorization completes
  2. System triggers 1-cent alert to CCN
  3. CCN sends alert to client
  4. Verify delivery in system logs
- **Expected Result**: 
  - Alert sent successfully
  - Delivery confirmed in system
  - Alert includes new nominated account details
  - Alert includes request for €0.01 transfer
  - Gender-based salutation correct
- **Related Requirements**: AMNL-005
- **Priority**: High
- **Region**: NL
- **Notes**: Validates critical alert delivery

#### TC-022: Approval Confirmation Alert - After Name Check Success
- **Objective**: Verify confirmation alert sent when name check approves account
- **Preconditions**: 
  - Name check approves nominated account (TC-008 path)
- **Steps**:
  1. Name check completes with approval
  2. System triggers confirmation alert to CCN
  3. CCN sends alert to client
- **Expected Result**: 
  - Confirmation alert delivered
  - Alert confirms new nominated account is active
  - Alert references the approved account details
  - Execution status: AUTHORIZED
- **Related Requirements**: AMNL-011
- **Priority**: High
- **Region**: NL
- **Notes**: Positive outcome alert delivery

#### TC-023: Rejection Confirmation Alert - After Name Check Rejection
- **Objective**: Verify rejection alert sent when name check rejects account
- **Preconditions**: 
  - Name check rejects nominated account (TC-009 path)
- **Steps**:
  1. Name check completes with rejection
  2. System triggers rejection alert to CCN
  3. CCN sends alert to client
- **Expected Result**: 
  - Rejection alert delivered
  - Alert explains change was unsuccessful
  - Alert indicates account reverted to previous value
  - Alert references old account details
- **Related Requirements**: AMNL-013
- **Priority**: High
- **Region**: NL
- **Notes**: Negative outcome alert delivery

---

### Functional Area 10: Removal Confirmation Alerts

#### TC-024: Removal Confirmation Alert - Internet Banking Path
- **Objective**: Verify confirmation alert sent after nominated account removal
- **Preconditions**: 
  - Removal authorized and processed (TC-010 path)
  - T24 update successful
- **Steps**:
  1. Authorization completes
  2. T24 removal processed
  3. System triggers confirmation alert to CCN
  4. CCN sends alert to client
- **Expected Result**: 
  - Confirmation alert delivered
  - Alert confirms removal successful
  - Alert reference previous account details (removed)
  - Status: AUTHORIZED
- **Related Requirements**: AMNL-005
- **Priority**: Medium
- **Region**: NL
- **Notes**: Removal confirmation delivery via CCN

---

### Functional Area 11: Authorization Rejection Scenarios

#### TC-025: MidOffice Rejects Nominated Account Authorization
- **Objective**: Verify rejection of nominated account change authorization reverts status
- **Preconditions**: 
  - Authorization task pending
  - MidOffice user has appropriate role
- **Steps**:
  1. MidOffice user opens task
  2. MidOffice user clicks Reject
  3. System reverts status to `TO BE UPDATED`
  4. Task closed
- **Expected Result**: 
  - Status: `TO BE UPDATED`
  - Posting restriction 12 removed from T24
  - Client not alerted (change rejected before alert sent)
  - Task marked as rejected in audit
- **Related Requirements**: AMNL-004
- **Priority**: High
- **Region**: NL
- **Notes**: Rejection of first authorization level

#### TC-026: Dual Authorization Rejection - Account Type Change
- **Objective**: Verify rejection of account type change by second user
- **Preconditions**: 
  - Change request in `TO BE AUTHORIZED` status
  - Second user reviews and rejects
- **Steps**:
  1. Second user opens authorization
  2. Second user rejects account type change
  3. System reverts status to `AUTHORIZED`
  4. Original account type restored
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - Account type: Original (pre-change)
  - No T24 update sent
  - Change marked as rejected in audit
- **Related Requirements**: AMNL-008
- **Priority**: Medium
- **Region**: NL
- **Notes**: Second-level authorization rejection

---

### Functional Area 12: Access Control & Permissions

#### TC-027: Unauthorized User - Cannot Authorize Dual Changes
- **Objective**: Verify unauthorized user cannot approve changes requiring dual authorization
- **Preconditions**: 
  - Change request awaiting authorization
  - User lacks authorization role (e.g., not MidOffice, not second user)
- **Steps**:
  1. User attempts to authorize change
  2. System checks user permissions
  3. Verify authorization blocked
- **Expected Result**: 
  - Access denied error
  - Authorization button/link not accessible
  - Change remains in `TO BE AUTHORIZED` status
  - Audit log records access denial
- **Related Requirements**: Authorization controls implicit in AMNL
- **Priority**: High
- **Region**: NL
- **Notes**: Validates role-based access control for authorizations

---

## Edge Cases & Open Questions

### Documented Open Question
- **OQ-001**: Multiple Changes Pending - What should happen if another change is requested while one is still pending (TC-020)?
  - **Current Status**: Affects nominated accounts, posting restrictions, account types
  - **Proposed Answer**: Webservice requests should be blocked before reaching MORe
  - **Test Case**: TC-020
  - **Resolution**: Requires stakeholder decision before implementation

---

## Traceability Matrix

| TC ID | Scenario | Requirement | Priority | Region | Functional Area | Test Type |
|-------|----------|-------------|----------|--------|-----------------|-----------|
| TC-001 | View account details basic | AMNL-001 | High | NL | View Account | Happy Path |
| TC-002 | T24 integration success | AMNL-001 | High | NL | View Account | Integration |
| TC-003 | Add nominated account IB flow | AMNL-002,003,004,005 | High | NL | Nominated Account Add | Happy Path |
| TC-004 | Task details display | AMNL-003,004 | High | NL | Nominated Account Add | Validation |
| TC-005 | MidOffice authorization | AMNL-004,006 | High | NL | Nominated Account Add | Authorization |
| TC-006 | Alert salutation male/female | AMNL-005 | Medium | NL | Nominated Account Add | Validation |
| TC-007 | Posting restriction 12 set | AMNL-003 | High | NL | Nominated Account Add | Integration |
| TC-008 | Name check approved | AMNL-006,011,012 | High | NL | Name Check | Happy Path |
| TC-009 | Name check rejected | AMNL-006,010,013 | High | NL | Name Check | Authorization |
| TC-010 | Remove nominated IB | AMNL-002,005 | High | NL | Nominated Account Remove | Happy Path |
| TC-011 | Remove nominated MORe | AMNL-002,005 | High | NL | Nominated Account Remove | Authorization |
| TC-012 | Update posting restriction | AMNL-007 | High | NL | Posting Restrictions | Happy Path |
| TC-013 | Posting restriction rejection | AMNL-007 | Medium | NL | Posting Restrictions | Authorization |
| TC-014 | Change account type joint to single | AMNL-008,012 | High | NL | Account Type Changes | Happy Path |
| TC-015 | Add POA relation | AMNL-008 | Medium | NL | Account Type Changes | Happy Path |
| TC-016 | Remove POA relation | AMNL-008 | Medium | NL | Account Type Changes | Happy Path |
| TC-017 | Second holder becomes main | AMNL-009,012 | Medium | NL | Account Type Changes | Happy Path |
| TC-018 | Account type change rejection | AMNL-008 | Medium | NL | Account Type Changes | Authorization |
| TC-019 | Online CCN pre-authorized | AMNL-003 | High | NL | Online Changes | Happy Path |
| TC-020 | Multiple pending changes | Open Question | Medium | NL | Open Questions | Exploratory |
| TC-021 | 1-cent alert delivery | AMNL-005 | High | NL | CCN Alerts | Integration |
| TC-022 | Approval confirmation alert | AMNL-011 | High | NL | CCN Alerts | Integration |
| TC-023 | Rejection confirmation alert | AMNL-013 | High | NL | CCN Alerts | Integration |
| TC-024 | Removal confirmation alert | AMNL-005 | Medium | NL | Removal Alerts | Integration |
| TC-025 | MidOffice rejection | AMNL-004 | High | NL | Authorization Rejection | Authorization |
| TC-026 | Dual auth rejection | AMNL-008 | Medium | NL | Authorization Rejection | Authorization |
| TC-027 | Unauthorized user access | Implicit | High | NL | Access Control | Security |

---

## Test Coverage Summary

### By Functional Area
| Area | Count | Priority Mix | Notes |
|------|-------|-------------|-------|
| View Account | 2 | 2H | Basic viewing + T24 integration |
| Nominated Account Add | 5 | 4H, 1M | Happy path + task details + alert salutation |
| Name Check Process | 2 | 2H | Approval and rejection paths |
| Nominated Account Remove | 2 | 2H | Internet Banking and MORe paths |
| Posting Restrictions | 2 | 1H, 1M | Update and rejection |
| Account Type/Relations | 5 | 1H, 4M | Joint to single, POA, holder transitions |
| Online CCN Changes | 1 | 1H | Pre-authorized flow |
| Open Questions | 1 | 1M | Pending clarification |
| CCN Alerts | 4 | 3H, 1M | 1-cent, approval, rejection, removal alerts |
| Authorization Rejection | 2 | 1H, 1M | MidOffice and dual auth rejection |
| Access Control | 1 | 1H | Unauthorized user prevention |
| **TOTAL** | **27** | **18H, 9M** | Focused coverage |

### By Priority
- **High (18)**: Core flows, critical integrations, authorizations, access control
- **Medium (9)**: Alternative paths, secondary functionality

### By Region
- **NL (27)**: All test cases for Netherlands implementation
- **DE (0)**: Separate test case document for Germany

### By Test Type
| Type | Count | Purpose |
|------|-------|---------|
| Happy Path | 10 | Normal successful flows |
| Authorization | 7 | Approval/rejection/dual auth flows |
| Integration | 6 | T24, CCN, CoCoNet API interactions |
| Validation | 2 | Task details and alert content validation |
| Security | 1 | Access control verification |
| Exploratory | 1 | Open question documentation |

---

## Next Steps

1. **Review & Validation** - QA engineer reviews test cases for accuracy
2. **Clarify Open Questions** - Stakeholder provides decision on TC-020 behavior
3. **Prioritize for Automation** - Focus on High priority cases first
4. **Generate BDD Features** - Convert approved test cases to SpecFlow .feature files
5. **Implement Steps** - Develop C# step definitions for automation
6. **Execute & Refine** - Run tests and refine based on feedback

