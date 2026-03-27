# Account View & Maintenance - DE Test Cases

**Document Purpose**: Comprehensive test cases for Account View & Maintenance functionality in MORe DE (Germany), covering account viewing, nominated account management, posting restrictions, and account type changes.

**Scope**: Germany (DE) implementation based on GBI Update Account requirements  
**Total Test Cases**: 20  
**Generated**: 2026-02-10

---

## Scenario-Thinking Patterns Identified

### 1. State Transitions
Account updating follows explicit state transitions:
- Core flow: `TO BE UPDATED` → `TO BE AUTHORIZED` → `AUTHORIZED`
- Alternative: Rejection paths that revert to `TO BE UPDATED` or previous state
- Name check integration affects state progression when implemented
- Removal flow: `TO BE UPDATED` → `TO BE AUTHORIZED` → `AUTHORIZED` (or revert if rejected)

### 2. Authorization (Maker-Checker Pattern)
Dual authorization required for:
- **Account updates** (Employee creates → Second user approves)
- **Nominated account changes** (Similar to NL, MORe-controlled)
- **Posting restriction updates** (Employee changes → Second user approval)
- **Account type/relation changes** (MORe-only, requires second authorization)
- **Account removal operations** (Dual auth enforced)

### 3. Integration Points
Key integrations for DE implementation:
- **T24 DE**: Account updates, posting restrictions, counter-account changes
- **CCN**: Alerts and notifications for account changes
- **MORe API**: Internal system communication for state transitions

### 4. User Action Variants
Different workflows based on user type:
- **GBI Employees (MORe)**: Direct account updates with dual auth, full access to all functions
- **API/Automated**: Potential programmatic account updates (POST endpoint referenced)
- **Management Functions**: Special operations like account blocking, type changes

### 5. Edge Cases (EXCLUDED)
Speculative edge cases NOT documented in requirements therefore EXCLUDED:
- Concurrent modification attempts (not documented)
- System failure scenarios (not specified)
- Timeout handling (not mentioned)
- Data consistency issues (not addressed)
- Rollback scenarios on partial failures (not specified)

**Note**: DE documentation more focused on API/system operations than user-facing flows. NL documentation provides detailed flow specifications that likely apply similarly to DE.

### 6. Validation Rules
Business rules and constraints identified:
- **Account blocking**: Requires authorization before enforcement
- **Account type changes**: Specific valid transitions enforced
- **Posting restrictions**: Proper T24 integration required
- **Dual authorization**: Enforced for all account modifications
- **Audit trail**: Changes must be traceable

---

## Test Case Coverage

### Functional Area 1: View Account Details (DE)

#### TC-001: View Account - Basic Happy Path
- **Objective**: Verify MORe displays account details for DE account
- **Preconditions**: 
  - User logged into MORe with DE access
  - Account exists in T24 DE
  - User has view permissions
- **Steps**:
  1. User selects account from list
  2. View account details page
  3. Verify all data loads
- **Expected Result**: 
  - Account details display correctly
  - All sections load without error
  - Data matches T24 DE source
  - No partial data or missing fields
- **Related Requirements**: GBI account view functionality
- **Priority**: High
- **Region**: DE
- **Notes**: Core viewing capability for DE accounts

#### TC-002: View Account - Multiple Accounts per Customer
- **Objective**: Verify system displays all accounts linked to a customer
- **Preconditions**: 
  - Customer has multiple accounts in T24 DE
  - User has access to all accounts
- **Steps**:
  1. Access customer profile
  2. View linked accounts list
  3. Verify all accounts visible
  4. Select each account to verify data
- **Expected Result**: 
  - All linked accounts displayed
  - No duplicate accounts shown
  - Each account accessible for viewing
- **Related Requirements**: GBI account view functionality
- **Priority**: Medium
- **Region**: DE
- **Notes**: Multi-account handling for DE customers

#### TC-003: View Account - T24 DE Integration Success
- **Objective**: Verify T24 DE service retrieves correct account data
- **Preconditions**: 
  - Account linked to customer
  - T24 DE service operational
- **Steps**:
  1. Request account data in MORe
  2. System queries T24 DE
  3. Receive response with account details
- **Expected Result**: 
  - T24 responds successfully
  - Data complete and accurate
  - No data loss or corruption
  - Response within acceptable timeframe
- **Related Requirements**: T24 DE integration
- **Priority**: High
- **Region**: DE
- **Notes**: Validates T24 DE backend integration

---

### Functional Area 2: Update Account Basic Information

#### TC-004: Update Account - Happy Path
- **Objective**: Verify basic account information can be updated
- **Preconditions**: 
  - Account exists in MORe
  - User has update permissions
  - Second user available for authorization
  - Account in AUTHORIZED state
- **Steps**:
  1. Employee opens account in MORe
  2. Employee updates account information (general fields)
  3. Employee clicks Save
  4. Status changes to `TO BE UPDATED`
  5. Employee sends for authorization
  6. Status changes to `TO BE AUTHORIZED`
  7. Second user opens authorization
  8. Second user authorizes change
  9. Status changes to `AUTHORIZED`
  10. Change sent to T24 DE
- **Expected Result**: 
  - Account information updated in T24
  - Status: `AUTHORIZED`
  - Change recorded in audit trail
  - No data loss or corruption
- **Related Requirements**: GBI update account functionality
- **Priority**: High
- **Region**: DE
- **Notes**: Core account update flow

#### TC-005: Update Account - Rejection Reverts Changes
- **Objective**: Verify rejected account update reverts to original values
- **Preconditions**: 
  - Change request in `TO BE AUTHORIZED` status
  - Second user denies authorization
- **Steps**:
  1. Second user reviews change
  2. Second user clicks Reject
  3. System reverts status to `AUTHORIZED`
  4. Original values restored
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - All values reverted to pre-change state
  - No T24 update sent
  - Change marked as rejected
- **Related Requirements**: GBI authorization workflow
- **Priority**: High
- **Region**: DE
- **Notes**: Rejection path validation

#### TC-006: Update Account - Cancel Change
- **Objective**: Verify account update can be cancelled before authorization
- **Preconditions**: 
  - Account in `TO BE AUTHORIZED` status
  - User initiates cancellation
- **Steps**:
  1. Employee opens change request
  2. Employee clicks Cancel
  3. System reverts status to `AUTHORIZED`
  4. Original values restored
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - No T24 changes made
  - Change cancelled with audit record
- **Related Requirements**: GBI account update flow
- **Priority**: Medium
- **Region**: DE
- **Notes**: Allows cancellation of pending changes

#### TC-007: Update Account - Save Without Sending for Authorization
- **Objective**: Verify changes can be saved as draft before authorization
- **Preconditions**: 
  - Account in `AUTHORIZED` state
  - Employee making edits
- **Steps**:
  1. Employee opens account for editing
  2. Employee updates fields
  3. Employee clicks Save (but does not send)
  4. Status changes to `TO BE UPDATED`
  5. Form remains open for further editing
- **Expected Result**: 
  - Changes saved locally
  - Status: `TO BE UPDATED`
  - No T24 update yet
  - Changes can be edited further or sent later
- **Related Requirements**: GBI account update workflow
- **Priority**: Medium
- **Region**: DE
- **Notes**: Draft save functionality

---

### Functional Area 3: Account Blocking/Restrictions (DE)

#### TC-008: Block Account - Dual Authorization Required
- **Objective**: Verify account blocking requires dual authorization
- **Preconditions**: 
  - Account in normal (authorized) state
  - MORe user has blocking permission
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user click Block Account
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Status changes to `TO BE AUTHORIZED`
  6. Second user authorizes block
  7. Status changes to `AUTHORIZED`
  8. Block sent to T24 DE
- **Expected Result**: 
  - Account blocked in T24
  - Status: `AUTHORIZED`
  - Block effective immediately after authorization
  - Change recorded in audit
- **Related Requirements**: GBI account management
- **Priority**: High
- **Region**: DE
- **Notes**: Critical for fraud prevention, requires dual auth

#### TC-009: Unblock Account - Dual Authorization Required
- **Objective**: Verify unblocking an account requires dual authorization
- **Preconditions**: 
  - Account currently blocked
  - MORe user has unblock permission
  - Second user available
- **Steps**:
  1. MORe user opens blocked account
  2. MORe user clicks Unblock Account
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user authorizes unblock
  6. Status changes to `AUTHORIZED`
  7. Unblock sent to T24 DE
- **Expected Result**: 
  - Account unblocked in T24
  - Status: `AUTHORIZED`
  - Block removed
  - Change recorded
- **Related Requirements**: GBI account management
- **Priority**: High
- **Region**: DE
- **Notes**: Requires dual auth to prevent accidental unblocks

#### TC-010: Block Account - Rejection Cancels Block
- **Objective**: Verify rejection of block authorization cancels the blocking
- **Preconditions**: 
  - Block request in `TO BE AUTHORIZED` status
  - Second user denies authorization
- **Steps**:
  1. Second user rejects block
  2. Status reverts to `AUTHORIZED`
  3. Block cancelled
- **Expected Result**: 
  - Account remains unblocked
  - Status: `AUTHORIZED`
  - No T24 block sent
- **Related Requirements**: GBI authorization workflow
- **Priority**: High
  **Region**: DE
- **Notes**: Prevents unauthorized account blocks

---

### Functional Area 4: Update Nominated Account (DE)

#### TC-011: Update Nominated Account - MORe Path
- **Objective**: Verify updating nominated account from MORe with dual auth
- **Preconditions**: 
  - Account has existing nominated account
  - MORe user has update permissions
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user updates nominated account details
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user authorizes
  6. Status changes to `AUTHORIZED`
  7. Update sent to T24 DE
- **Expected Result**: 
  - Nominated account updated in T24
  - Status: `AUTHORIZED`
  - Change recorded
  - Previous account details preserved in audit
- **Related Requirements**: GBI account maintenance
- **Priority**: High
- **Region**: DE
- **Notes**: MORe-only nominated account update (no online flow if separate)

#### TC-012: Update Nominated Account - Set to None (Remove)
- **Objective**: Verify nominated account can be removed/cleared
- **Preconditions**: 
  - Account has nominated account set
  - MORe user authorized to make change
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user clears/removes nominated account
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user approves removal
  6. Status changes to `AUTHORIZED`
  7. Update sent to T24 DE (nominated account = none)
- **Expected Result**: 
  - Nominated account cleared
  - Status: `AUTHORIZED`
  - T24 updated to remove nomination
  - Removal date recorded
- **Related Requirements**: GBI account maintenance
- **Priority**: Medium
- **Region**: DE
- **Notes**: Allows clearing of nominated accounts

---

### Functional Area 5: Posting Restrictions (DE)

#### TC-013: Update Posting Restriction - Add Restriction
- **Objective**: Verify new posting restriction can be added with dual auth
- **Preconditions**: 
  - Account in normal state
  - MORe user authorized to change restrictions
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user adds posting restriction
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user authorizes
  6. Status changes to `AUTHORIZED`
  7. Restriction sent to T24 DE
- **Expected Result**: 
  - Posting restriction applied in T24
  - Status: `AUTHORIZED`
  - Effective immediately
  - Recorded in audit
- **Related Requirements**: GBI account management
- **Priority**: High
- **Region**: DE
- **Notes**: Controls account transaction posting capabilities

#### TC-014: Update Posting Restriction - Remove Restriction
- **Objective**: Verify posting restriction can be removed with dual auth
- **Preconditions**: 
  - Account has posting restriction applied
  - MORe user authorized
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user removes posting restriction
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user approves removal
  6. Status changes to `AUTHORIZED`
  7. Removal sent to T24 DE
- **Expected Result**: 
  - Restriction removed from T24
  - Status: `AUTHORIZED`
  - Account returns to normal posting
  - Change logged
- **Related Requirements**: GBI account management
- **Priority**: High
- **Region**: DE
- **Notes**: Removes account transaction restrictions

#### TC-015: Posting Restriction Rejection - Reverts Change
- **Objective**: Verify rejected posting restriction change reverts to original
- **Preconditions**: 
  - Restriction change in `TO BE AUTHORIZED` status
  - Second user denies authorization
- **Steps**:
  1. Second user rejects restriction change
  2. Status reverts to `AUTHORIZED`
  3. Original restriction restored
- **Expected Result**: 
  - Status: `AUTHORIZED`
  - Original restriction remains in effect
  - No T24 update sent
  - Change marked rejected
- **Related Requirements**: GBI authorization workflow
- **Priority**: Medium
- **Region**: DE
- **Notes**: Rollback of restriction changes

---

### Functional Area 6: Account Type Changes (DE)

#### TC-016: Change Account Type - Happy Path
- **Objective**: Verify account type can be changed with dual authorization
- **Preconditions**: 
  - Account in valid state for type change
  - New type is valid transition
  - MORe user authorized
  - Second user available
- **Steps**:
  1. MORe user opens account
  2. MORe user selects new account type
  3. Status changes to `TO BE UPDATED`
  4. User sends for authorization
  5. Second user authorizes type change
  6. Status changes to `AUTHORIZED`
  7. Type change sent to T24 DE
- **Expected Result**: 
  - Account type updated in T24
  - Status: `AUTHORIZED`
  - Type-specific behavior activated
  - Change recorded with old and new types
- **Related Requirements**: GBI account management
- **Priority**: High
- **Region**: DE
- **Notes**: Allows account type transitions with proper controls

#### TC-017: Change Account Type - Rejection Reverts Type
- **Objective**: Verify rejected account type change reverts to original type
- **Preconditions**: 
  - Type change in `TO BE AUTHORIZED` status
  - Second user denies authorization
- **Steps**:
  1. Second user rejects type change
  2. Status reverts to `AUTHORIZED`
  3. Original type restored
- **Expected Result**: 
  - Account type: Original (pre-change)
  - Status: `AUTHORIZED`
  - No T24 update sent
  - Change marked rejected
- **Related Requirements**: GBI authorization workflow
- **Priority**: Medium
- **Region**: DE
- **Notes**: Reverts invalid type transitions

### Functional Area 7: Authorization Workflow (DE)

#### TC-018: Authorization Task - Task Created with Correct Status
- **Objective**: Verify authorization task created with correct initial state
- **Preconditions**: 
  - Account change submitted for authorization
  - Task creation triggered
- **Steps**:
  1. Verify task creation
  2. Check task properties
  3. Verify assigned user/role
- **Expected Result**: 
  - Task status: "Not started" or "Pending"
  - Task created date: Current date
  - Assigned to: Appropriate authorization role
  - Change type documented
  - Account reference linked
- **Related Requirements**: GBI authorization workflow
- **Priority**: Medium
  **Region**: DE
- **Notes**: Validates task creation for authorization

#### TC-019: Unauthorized User - Cannot Authorize Changes
- **Objective**: Verify user without authorization role cannot approve changes
- **Preconditions**: 
  - Change in `TO BE AUTHORIZED` status
  - User lacks authorization permissions
- **Steps**:
  1. User attempts to authorize change
  2. System checks permissions
  3. Verify authorization blocked
- **Expected Result**: 
  - Access denied error
  - Authorization button/link disabled
  - Change remains in `TO BE AUTHORIZED`
  - Access denial logged in audit
- **Related Requirements**: Access control implicit in GBI
- **Priority**: High
- **Region**: DE
- **Notes**: Enforces role-based access control

---

### Functional Area 8: Audit & Compliance (DE)

#### TC-020: Audit Trail - All Changes Recorded
- **Objective**: Verify all account changes are properly recorded in audit trail
- **Preconditions**: 
  - Account modification completed
  - Change authorized and applied
- **Steps**:
  1. Complete account update (happy path)
  2. Access audit trail
  3. Find change record
  4. Verify complete information
- **Expected Result**: 
  - Change type recorded (Update Account, Add Holder, etc.)
  - Original values preserved
  - New values recorded
  - User ID of initiator recorded
  - User ID of authorizer recorded
  - Change date/time recorded
  - Status transitions logged
  - T24 integration status recorded
- **Related Requirements**: GBI compliance requirements
- **Priority**: High
  **Region**: DE
- **Notes**: Critical for regulatory compliance and traceability

---

## Edge Cases & Open Questions

No explicit open questions documented in GBI update account specification. All documented requirements addressed through test cases above.

---

## Traceability Matrix

| TC ID | Scenario | Requirement | Priority | Region | Functional Area | Test Type |
|-------|----------|-------------|----------|--------|-----------------|-----------|
| TC-001 | View account basic | GBI view | High | DE | View Account | Happy Path |
| TC-002 | View multiple accounts | GBI view | Medium | DE | View Account | Happy Path |
| TC-003 | T24 DE integration | T24 DE | High | DE | View Account | Integration |
| TC-004 | Update account happy path | GBI update | High | DE | Account Update | Happy Path |
| TC-005 | Update rejection | GBI auth | High | DE | Account Update | Authorization |
| TC-006 | Cancel change | GBI workflow | Medium | DE | Account Update | Happy Path |
| TC-007 | Save as draft | GBI workflow | Medium | DE | Account Update | Happy Path |
| TC-008 | Block account | GBI manage | High | DE | Blocking/Restrictions | Authorization |
| TC-009 | Unblock account | GBI manage | High | DE | Blocking/Restrictions | Authorization |
| TC-010 | Block rejection | GBI auth | High | DE | Blocking/Restrictions | Authorization |
| TC-011 | Update nominated account | GBI maintain | High | DE | Nominated Account | Happy Path |
| TC-012 | Remove nominated account | GBI maintain | Medium | DE | Nominated Account | Happy Path |
| TC-013 | Add posting restriction | GBI manage | High | DE | Posting Restrictions | Happy Path |
| TC-014 | Remove posting restriction | GBI manage | High | DE | Posting Restrictions | Happy Path |
| TC-015 | Restriction rejection | GBI auth | Medium | DE | Posting Restrictions | Authorization |
| TC-016 | Change account type | GBI manage | High | DE | Account Type Changes | Happy Path |
| TC-017 | Type rejection | GBI auth | Medium | DE | Account Type Changes | Authorization |
| TC-018 | Task creation | GBI auth | Medium | DE | Authorization | Validation |
| TC-019 | Unauthorized access | Access control | High | DE | Security | Security |
| TC-020 | Audit trail | GBI compliance | High | DE | Audit | Compliance |

---

## Test Coverage Summary

### By Functional Area
| Area | Count | Priority Mix | Notes |
|------|-------|-------------|-------|
| View Account | 3 | 2H, 1M | Basic viewing + T24 integration + multi-account |
| Account Update | 4 | 1H, 3M | Happy path, rejection, cancellation, draft |
| Blocking/Restrictions | 3 | 2H, 1M | Block, unblock, rejection |
| Nominated Account | 2 | 1H, 1M | Update and removal |
| Posting Restrictions | 3 | 2H, 1M | Add, remove, rejection |
| Account Type Changes | 2 | 1H, 1M | Type change and rejection |
| Authorization | 2 | 1H, 1M | Task creation and unauthorized access |
| Audit & Compliance | 1 | 1H | Complete audit trail |
| **TOTAL** | **20** | **13H, 7M** | Focused DE coverage |

### By Priority
- **High (13)**: Core flows, critical integrations, dual auth, security
- **Medium (7)**: Alternative paths, secondary functions

### By Region
- **DE (20)**: All test cases for Germany implementation
- **NL (27)**: Separate test case document for Netherlands

### By Test Type
| Type | Count | Purpose |
|------|-------|---------|
| Happy Path | 10 | Normal successful flows |
| Authorization | 6 | Approval/rejection/dual auth |
| Integration | 1 | T24 integration |
| Validation | 1 | Task creation validation |
| Security | 1 | Access control |
| Compliance | 1 | Audit trail and regulations |

---

## Key Differences: NL vs DE Implementation

| Aspect | NL | DE |
|--------|----|----|
| **Online Channel** | Internet Banking + CCN alerts | Not documented in GBI spec |
| **Name Check Process** | Explicit state (NAMECHECK TO BE AUTHORIZED) | Not documented in GBI |
| **Nominated Account** | Dual-step, alert-driven with 1-cent transfer | Direct update process |
| **Focus** | User-facing flows, client interactions | System operations, admin functions |
| **Integration Points** | CoCoNet API for online, CCN for alerts | T24 DE, internal MORe APIs |
| **Test Case Count** | 27 (includes client flows) | 20 (system/admin focused) |

---

## Next Steps

1. **Review & Validation** - QA engineer validates test cases for Germany system
2. **Clarify Implementation Gaps** - Confirm GBI-specific behaviors not in NL
3. **Merge Equivalent Cases** - Identify which NL tests apply identically to DE
4. **Prioritize for Automation** - Focus on High priority cases
5. **Generate BDD Features** - Convert to SpecFlow .feature files for German system
6. **Implement Steps** - Develop C# step definitions specific to DE
7. **Execute & Refine** - Run tests and adjust based on GBI feedback

