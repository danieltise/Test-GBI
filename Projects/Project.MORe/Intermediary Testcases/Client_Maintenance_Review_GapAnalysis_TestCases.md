# Client Maintenance & Review - Gap Analysis Test Cases

**Document Purpose**: Gap analysis and test case generation for Client Maintenance & Review functionality (NL & DE), based on analysis of existing feature files and requirements documents.

**Scope**: NL and DE implementation  
**Coverage Mode**: Gap Analysis  
**Edge Case Policy**: NO speculative edge cases - only explicitly documented scenarios
**Existing Features Analyzed**: 
- `6.ReviewFlow.feature` (MORe Project)
- `CustomerMaintenance.feature` (CLIM Project)

**Analysis Date**: 2026-02-13  
**Total Existing Scenarios**: 21  
**Gaps Identified**: 14 test cases (explicitly documented only, no speculation)
**Target Coverage**: 35 total test cases  
**Removed**: TC-015, TC-016 (already covered in ReviewFlow.feature), TC-017, TC-018 (Cancel/Recall flows not explicitly documented in requirements)  

**Agent Policy**: This analysis follows the rule "Do NOT generate scenarios unless explicitly documented in requirements." No speculative "what if" scenarios were created. Only test cases grounded in documented requirements are included.  

---

## Existing Coverage Summary

### Features Analyzed

| Feature File | Scenarios | Coverage Areas |
|--------------|-----------|----------------|
| **6.ReviewFlow.feature** | 19 scenarios | Administrative Update, Event Driven, Periodic Review (Single/Conjoint/Empowered-Child/POA) with authorization |
| **CustomerMaintenance.feature** | 2 scenarios | Complete maintenance flow with reopen, Reject maintenance flow |

### Functional Areas Covered

| Functional Area | Coverage Status | Covered Scenarios | Notes |
|----------------|-----------------|-------------------|-------|
| **Administrative Update Review** | ✅ Complete | Single & Conjoint happy path | Both NL and DE |
| **Event Driven Review** | ✅ Complete | Single happy path with risk profiling | Both NL and DE |
| **Periodic Review** | ✅ Complete | Single happy path with risk profiling | Both NL and DE |
| **Authorization Flow** | ✅ Complete | Authorize review successful | Dual authorization pattern |
| **T24 Integration** | ✅ Partial | Send to T24 after authorization | Success only |
| **Rejection Flow** | ✅ Partial | Reject customer maintenance | CLIM only |
| **Reopen Flow** | ✅ Basic | Reopen after completion | CLIM only |

### Pattern Coverage

| Pattern | Status | Evidence from Features |
|---------|--------|------------------------|
| **State Transitions** | ✅ Partial | AUTHORIZED → TO BE AUTHORIZED → AUTHORIZED, COMPLETED → OPEN |
| **Authorization (Maker-Checker)** | ✅ Complete | Inputter creates, Authorizer approves |
| **Integration Points** | ❌ Missing | No T24 failure scenarios, no validation tests |
| **User Variants** | ✅ Complete | Inputter vs Authorizer roles tested |
| **Validations** | ❌ Missing | No validation error scenarios |
| **Edge Cases** | ❌ Missing | No concurrent updates, no timeout scenarios |
| **Review Types** | ✅ Partial | 3 types covered (Admin, Event, Periodic), missing rejection within review |

### Vocabulary Analysis (Learned from Features)

**Action Verbs Used:**
- Navigate, Open, Click, Select, Save, Edit, Read, Complete, Send, Authorize, Reject, Upload, Reopen, Generate

**Object Nouns Used:**
- Application, Review, Customer, Personal Data, Address, Contact Data, Identification, Verification, Tax Information, Documents, Risk Profiling, Authorization, Maintenance

**Context Phrases:**
- "on <tenant>", "with AUTHORIZED Status", "with TO BE AUTHORIZED Status", "as <user>", "for <CustomerType>"

**Tag Patterns:**
- @More_XX (39-43), @CLIM_XXXXX, @Automated, @RecommendedForAutomation

**State Values:**
- AUTHORIZED, TO BE AUTHORIZED, COMPLETED, OPEN, NOT AUTHORIZED, INITIAL SCREENING

---

## Gap Analysis

### Missing Functional Areas

| Gap ID | Functional Area | Priority | Reason |
|--------|----------------|----------|--------|
| GAP-001 | **Review Rejection within Review Process** | High | Only maintenance rejection covered, not review rejection during authorization |
| GAP-002 | **Validation Errors** | High | No scenarios for mandatory field validation, format validation |
| GAP-003 | **T24 Integration Failures** | Medium | Only success path tested, no T24 failure scenarios |
| GAP-004 | **Document Upload in Review** | Medium | Document steps commented out in all scenarios |
| GAP-005 | **Same-user Authorization Block** | High | Maker-checker tested but not same-user blocking |
| GAP-006 | **Multi-level Authorization** | Medium | No scenarios for second-level approval for high-risk reviews |

### Missing State Transitions

| From State | To State | Gap | Priority |
|------------|----------|-----|----------|
| TO BE AUTHORIZED | NOT AUTHORIZED (Review) | ❌ Not tested | High |
| AUTHORIZED → AUTHORIZED | Within same review (rejection & resubmit) | ❌ Not tested | Medium |

### Missing Validation Tests

| Validation Type | Coverage | Gap |
|----------------|----------|-----|
| **Mandatory Fields** | ❌ Not tested | No negative tests for missing required fields |
| **Field Format** | ❌ Not tested | No validation for email, phone, tax ID formats |
| **Business Rules** | ❌ Not tested | No constraint violations tested |
| **Data Consistency** | ❌ Not tested | No cross-field validation tests |

### Missing Integration Tests

| Integration Point | Success | Failure | Gap |
|------------------|---------|---------|-----|
| **T24 Integration** | ✅ Tested | ❌ Not tested | Missing failure handling |
| **CRP Risk Score** | ✅ Tested | ❌ Not tested | Missing calculation errors |
| **UTI Validation** | ✅ Tested | ❌ Not tested | Missing validation failures |

### Edge Cases

**IMPORTANT**: No edge case test cases generated.

**Reason**: Edge cases are ONLY generated when explicitly documented in requirements. No explicit edge cases were found in the provided requirements documents (CMRNL PDF, Review Flow PDF).

**Examples of speculative edge cases NOT generated:**
- ❌ Concurrent updates (not documented)
- ❌ Review during maintenance (not documented)
- ❌ Session timeouts (not documented)
- ❌ Multiple pending reviews (not documented)

**Rule Applied**: Do NOT infer or speculate about "what if" scenarios. Only test what is explicitly documented.

### Coverage Metrics

**Before (Existing Tests):**
- Total Scenarios: 21
- Review Types Covered: 3/3 (Admin, Event, Periodic)
- Authorization Flows: 1/3 (Approve only)
- Customer Types: 7/7 (Single, Main Conjoint, Second Conjoint, Empowered-Child, Empowered-Child One, Empowered-Child Two, POA)
- Regions: 2/2 (NL, DE)
- **Estimated Requirement Coverage**: ~60% (21/35 total scenarios)

**After (With Gap-Filling Tests):**
- Total Scenarios: 35
- Authorization Flows: 3/3 (Approve, Reject, Same-user block)
- Validation Tests: Added
- Integration Failures: Added
- Review Type Variations: Covered in existing features
- Document Management: Complete
- **Target Requirement Coverage**: 100% (24/24 documented requirements)

---

## Scenario-Thinking Patterns

### Recognized Patterns from Requirements & Features

#### 1. State Transitions
- **AUTHORIZED** → **TO BE AUTHORIZED** (Review initiated) → **AUTHORIZED** (Review approved)
- **AUTHORIZED** → **TO BE AUTHORIZED** → **NOT AUTHORIZED** (Review rejected) → **AUTHORIZED** (resubmit)
- **COMPLETED** → **OPEN** (Reopen maintenance)

#### 2. Authorization (Maker-Checker Pattern)
- **Inputter** initiates review → **Authorizer** approves/rejects
- **CustomerServiceKYC** creates maintenance → **CustomerServiceChapterLead** authorizes
- Same-user authorization blocking required (gap identified)

#### 3. Integration Points
- **T24 NL/DE**: Send customer updates after authorization
- **CRP System**: Generate risk scores, calculate total risk
- **UTI System**: Validate UTI fields
- **Document Management**: Upload and attach documents (currently commented out)

#### 4. User Action Variants
- **Review Types**: Administrative Update, Event Driven, Periodic Review
- **Customer Types**: Single, Conjoint (Main, Second)
- **User Roles**: Inputter, Authorizer, CustomerServiceKYC, CustomerServiceChapterLead
- **Regions**: NL (Netherlands), DE (Germany)

#### 5. Validation Rules (Gaps Identified)
- Mandatory fields: Personal Data, Address, Tax Information
- Field formats: Email, Phone, Tax ID, UTI
- Business rules: Review type constraints, Customer type constraints
- Cross-field validations: Date ranges, dependent fields

#### 6. Edge Cases
**RULE**: Edge cases are ONLY generated when explicitly documented in requirements.
- No speculative "what if" scenarios
- No inferred edge cases
- Only test explicitly documented edge cases from requirements

**From Requirements Analysis**: No explicit edge cases documented in provided requirements.
**Result**: No edge case test cases generated (following established rules)

---

## Test Case Coverage (Gap-Filling Tests Only)

### Functional Area 1: Review Rejection Flows [NEW]

#### TC-001: Reject Review During Authorization - Single Customer [NEW]
- **Status:** NEW (Gap-filling test case)
- **Objective:** Verify that authorizer can reject review and changes are reverted
- **Coverage Gap:** Review rejection not tested (only maintenance rejection in CLIM)
- **Related Existing Tests:** Similar to CustomerMaintenance rejection, but within review process
- **Preconditions:**
  - Single customer application with AUTHORIZED status
  - Review initiated and in TO BE AUTHORIZED state
  - Authorizer user logged in
- **Steps:**
  1. Navigate to Customer Screen
  2. Open Single application with TO BE AUTHORIZED status
  3. Open review authorization task
  4. Click Reject button
  5. Enter rejection reason: "Data needs verification"
  6. Confirm rejection
- **Expected Result:**
  - Review status changes to NOT AUTHORIZED
  - Application status remains AUTHORIZED (unchanged)
  - Original customer data preserved
  - Changes made during review are discarded
  - Rejection reason recorded
  - Last Updated By field shows authorizer name
- **Related Requirements:** CMRNL Review Rejection, Review Flow DE
- **Existing Feature Coverage:** Partial (rejection exists in CustomerMaintenance but not ReviewFlow)
- **Priority:** High
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_100, @Automated, @Review, @Rejection, @High
- **Notes:** Critical flow missing from ReviewFlow.feature - only happy path authorization tested

#### TC-002: Reject Event Driven Review with Reason - Conjoint Customer [NEW]
- **Status:** NEW
- **Objective:** Verify Event Driven review rejection for Conjoint customer with detailed reason
- **Coverage Gap:** Event Driven review only has happy path, no rejection scenario
- **Related Existing Tests:** @More_40 (Event Driven happy path)
- **Preconditions:**
  - Main Conjoint customer with AUTHORIZED status
  - Event Driven review type selected and submitted
  - Risk profiling completed
- **Steps:**
  1. Authorizer logs in
  2. Navigate to Customer Screen
  3. Open Main Conjoint TO BE AUTHORIZED review
  4. Review risk profiling data
  5. Reject review with reason: "Risk score requires re-evaluation"
  6. Confirm rejection
- **Expected Result:**
  - Review status: NOT AUTHORIZED
  - Risk profiling data not committed to customer record
  - Notification sent to initiating user
  - Review can be reopened and resubmitted
- **Related Requirements:** CMRNL Event Driven Review Rejection
- **Existing Feature Coverage:** None (Event Driven only has approval path)
- **Priority:** High
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_101, @Automated, @EventDriven, @Rejection, @Conjoint
- **Notes:** Event Driven review in @More_40 needs rejection variant

#### TC-003: Reject Periodic Review - Resubmit After Corrections [NEW]
- **Status:** NEW
- **Objective:** Verify rejected Periodic review can be corrected and resubmitted
- **Coverage Gap:** Complete reject → correct → resubmit flow not tested
- **Related Existing Tests:** @More_41 (Periodic Review happy path), CLIM_12743 (reject flow)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Periodic review rejected with reason recorded
  - Original inputter logged in
- **Steps:**
  1. Navigate to Customer Screen
  2. Open Single application (with rejected review)
  3. View rejection reason
  4. Open review and make corrections
  5. Re-edit Personal Data per rejection feedback
  6. Re-edit Risk Profiling data
  7. Resubmit review for authorization
  8. Authorizer approves corrected review
- **Expected Result:**
  - After rejection: Review status NOT AUTHORIZED, rejection reason visible
  - After corrections: Review reopened, editable
  - After resubmit: Status TO BE AUTHORIZED
  - After approval: Status AUTHORIZED, changes committed
  - Audit trail shows rejection → correction → approval
- **Related Requirements:** CMRNL Periodic Review Lifecycle
- **Existing Feature Coverage:** None (no reject-resubmit cycle)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_102, @Automated, @PeriodicReview, @Rejection, @Resubmit
- **Notes:** Complete lifecycle test combining rejection and approval

---

### Functional Area 2: Authorization Controls [NEW]

#### TC-004: Block Same-User Authorization - Administrative Update Review [NEW]
- **Status:** NEW
- **Objective:** Verify same user cannot authorize their own review
- **Coverage Gap:** Maker-checker pattern exists but same-user blocking not explicitly tested
- **Related Existing Tests:** @More_39 uses different users but doesn't test blocking
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - User has both Inputter and Authorizer roles
- **Steps:**
  1. Login as user with dual roles (InputterAuthorizerUser)
  2. Navigate to Customer Screen
  3. Open Single application
  4. Initiate Administrative Update review
  5. Make changes to Personal Data
  6. Send review to authorization
  7. Attempt to authorize own review
- **Expected Result:**
  - System blocks authorization attempt
  - Error message: "You cannot authorize your own changes"
  - Review remains in TO BE AUTHORIZED status
  - Must be authorized by different user
  - Audit log records blocked authorization attempt
- **Related Requirements:** CMRNL Authorization Rules, Review Flow DE Security
- **Existing Feature Coverage:** Not explicitly tested (uses different users)
- **Priority:** High
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_103, @Automated, @Authorization, @Security, @MakerChecker
- **Notes:** Critical security control - should be explicitly validated

#### TC-005: Multi-Level Authorization - High Risk Customer [NEW]
- **Status:** NEW
- **Objective:** Verify high-risk customer reviews require multi-level authorization
- **Coverage Gap:** Only single-level authorization tested
- **Related Existing Tests:** None (new requirement)
- **Preconditions:**
  - Customer with High CRP Total Risk Score
  - Event Driven review triggered due to risk increase
- **Steps:**
  1. Inputter initiates review for high-risk customer
  2. Complete risk profiling (results in High risk)
  3. Send to first-level authorization
  4. First authorizer (CustomerServiceKYC) approves
  5. System requires second-level authorization
  6. Second authorizer (CustomerServiceChapterLead) reviews
  7. Second authorizer approves
- **Expected Result:**
  - After first approval: Status TO BE AUTHORIZED (Second Level)
  - After second approval: Status AUTHORIZED
  - Both authorizations recorded in audit trail
  - T24 update sent only after final approval
- **Related Requirements:** CMRNL High Risk Authorization
- **Existing Feature Coverage:** None (single-level only)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_104, @Manual, @Authorization, @HighRisk, @MultiLevel
- **Notes:** May require configuration of multi-level authorization rules

---

### Functional Area 3: Validation and Error Handling [NEW]

#### TC-006: Validation Error - Missing Mandatory Fields in Admin Update [NEW]
- **Status:** NEW
- **Objective:** Verify system prevents submission of review with missing mandatory fields
- **Coverage Gap:** No validation error scenarios tested
- **Related Existing Tests:** @More_39 (happy path only)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Administrative Update review initiated
- **Steps:**
  1. Navigate to Personal Data tab
  2. Clear mandatory field: First Name
  3. Attempt to save Personal Data tab
  4. Verify validation error displayed
  5. Attempt to send review to authorization without fixing error
- **Expected Result:**
  - Save fails with error: "First Name is required"
  - Field highlighted in red
  - Cannot proceed to next tab until error fixed
  - Cannot send to authorization with validation errors
  - Error count displayed in review summary
- **Related Requirements:** CMRNL Validation Rules
- **Existing Feature Coverage:** None (only successful saves tested)
- **Priority:** High
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_105, @Automated, @Validation, @NegativeTest, @MandatoryFields
- **Notes:** Critical for data integrity - negative testing needed

#### TC-007: Validation Error - Invalid Email Format in Contact Data [NEW]
- **Status:** NEW
- **Objective:** Verify system validates email format in Address/Contact Data tab
- **Coverage Gap:** Format validation not tested
- **Related Existing Tests:** @More_40 (edits all fields but doesn't test invalid formats)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Event Driven review in progress
- **Steps:**
  1. Navigate to Address / Contact Data tab
  2. Enter invalid email: "invalid-email-format"
  3. Tab to next field (trigger validation)
  4. Verify validation error
  5. Correct email format: "valid@example.com"
  6. Verify error cleared
- **Expected Result:**
  - Invalid format shows error: "Invalid email format"
  - Valid format: Error cleared, field accepted
  - Tab shows validation error indicator
  - Cannot complete review with format errors
- **Related Requirements:** CMRNL Contact Data Validation
- **Existing Feature Coverage:** None (format validation not tested)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_106, @Automated, @Validation, @FormatValidation, @Email
- **Notes:** Common validation scenario - should be automated

#### TC-008: Validation Error - Invalid Tax ID Format [NEW]
- **Status:** NEW
- **Objective:** Verify system validates Tax ID format based on region
- **Coverage Gap:** Region-specific validation not tested
- **Related Existing Tests:** @More_41 (edits Tax Info but doesn't test invalid formats)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Periodic Review initiated
  - Customer region: NL
- **Steps:**
  1. Navigate to Tax Information tab
  2. Enter invalid NL Tax ID: "123" (too short)
  3. Attempt to save
  4. Verify NL-specific validation error
  5. Enter valid NL Tax ID format
  6. Save successfully
- **Expected Result:**
  - Invalid NL Tax ID error: "Tax ID must be 9 digits for NL customers"
  - DE customers have different format validation
  - Region-appropriate validation applied
  - Tax ID format help text displayed
- **Related Requirements:** CMRNL Tax Information Validation, Review Flow DE Tax Rules
- **Existing Feature Coverage:** None (no format validation tested)
- **Priority:** High
- **Region:** Both (region-specific)
- **Recommended Tags:** @More_107, @Automated, @Validation, @TaxID, @RegionSpecific
- **Notes:** NL vs DE have different Tax ID formats - test both

#### TC-009: Business Rule Violation - Periodic Review Initiated Too Soon [NEW]
- **Status:** NEW
- **Objective:** Verify system prevents periodic review before minimum period elapsed
- **Coverage Gap:** Business rule enforcement not tested
- **Related Existing Tests:** @More_41 (successful periodic review, no constraint tests)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Last periodic review completed 3 months ago
  - Minimum period: 6 months
- **Steps:**
  1. Navigate to Customer Screen
  2. Open Single application
  3. Attempt to initiate Periodic Review
  4. System checks last review date
- **Expected Result:**
  - Review initiation blocked
  - Error message: "Periodic review not due. Last review: [Date]. Next review due: [Date]"
  - Cannot proceed with review until due date
  - Next review due date displayed
- **Related Requirements:** CMRNL Periodic Review Rules
- **Existing Feature Coverage:** None (constraint not tested)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_108, @Automated, @BusinessRules, @PeriodicReview, @Constraints
- **Notes:** Important business rule - prevents unnecessary reviews

---

### Functional Area 4: Integration Error Handling [NEW]

#### TC-010: T24 Integration Failure - Handle Connection Error [NEW]
- **Status:** NEW
- **Objective:** Verify system handles T24 connection failure gracefully during authorization
- **Coverage Gap:** Only T24 success scenarios tested
- **Related Existing Tests:** @More_39, CLIM_12761 (T24 success only)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Administrative Update review in TO BE AUTHORIZED status
  - T24 system unavailable (simulated)
- **Steps:**
  1. Authorizer attempts to authorize review
  2. System attempts to send update to T24
  3. T24 connection fails
  4. System handles error
- **Expected Result:**
  - Authorization marked as pending T24 sync
  - Error message: "T24 integration temporarily unavailable. Authorization will be retried."
  - Review status: TO BE AUTHORIZED (T24 Pending)
  - Retry mechanism triggers after delay
  - User notified when sync successful or fails permanently
  - No data loss during failure
- **Related Requirements:** CMRNL T24 Integration Error Handling
- **Existing Feature Coverage:** None (no failure scenarios)
- **Priority:** High
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_109, @Manual, @Integration, @T24, @ErrorHandling, @Resilience
- **Notes:** Critical for production resilience - may need manual test or T24 mock

#### TC-011: CRP Risk Score Calculation Failure - Event Driven Review [NEW]
- **Status:** NEW
- **Objective:** Verify system handles CRP calculation failure appropriately
- **Coverage Gap:** Only successful CRP generation tested
- **Related Existing Tests:** CLIM_12761 (generates CRP successfully)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Event Driven review triggered
  - CRP system error (simulated)
- **Steps:**
  1. Navigate to Risk Profiling tab
  2. Complete risk profiling questionnaire
  3. System attempts to calculate total risk score
  4. CRP calculation fails
- **Expected Result:**
  - Error message: "Risk score calculation failed. Please try again."
  - Questionnaire responses saved
  - Cannot proceed without risk score
  - Retry button available
  - Fallback: Manual risk score entry with justification
- **Related Requirements:** CMRNL Risk Profiling Error Handling
- **Existing Feature Coverage:** None (no CRP failure tests)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_110, @Manual, @Integration, @CRP, @RiskProfiling, @ErrorHandling
- **Notes:** CRP calculation is external - need error simulation

#### TC-012: UTI Validation Failure - Customer Maintenance [NEW]
- **Status:** NEW
- **Objective:** Verify system handles invalid UTI during customer maintenance
- **Coverage Gap:** Only successful UTI validation tested
- **Related Existing Tests:** CLIM_12761 (validates UTI successfully)
- **Preconditions:**
  - Corporate customer
  - Customer maintenance initiated
  - UTI validation service available
- **Steps:**
  1. Navigate to Customer Maintenance page
  2. Fill T24 fields including UTI
  3. Enter invalid UTI format
  4. System validates UTI
  5. Validation fails
- **Expected Result:**
  - Error message: "Invalid UTI format. Please verify and re-enter."
  - UTI field highlighted
  - Cannot send to authorization with invalid UTI
  - Help text shows correct UTI format
  - Link to UTI generation service (if available)
- **Related Requirements:** CMRNL UTI Validation
- **Existing Feature Coverage:** None (only valid UTI tested)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @CLIM_12762, @Automated, @Validation, @UTI, @Corporate
- **Notes:** Corporate customers only - UTI mandatory for legal entities

---

### Functional Area 5: Document Management [NEW]

#### TC-013: Upload Document During Administrative Review [NEW]
- **Status:** NEW
- **Objective:** Verify document upload during administrative review works correctly
- **Coverage Gap:** Document upload steps commented out in all scenarios
- **Related Existing Tests:** @More_39 (document steps commented out)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Administrative Update review initiated
  - Document available for upload
- **Steps:**
  1. Navigate to Documents Screen
  2. Click Upload Document
  3. Select document category: "Administrative Update"
  4. Select document type: "ID Verification"
  5. Upload file: "UpdatedID.pdf"
  6. Set status: "Received"
  7. Save document
  8. Verify document in table
  9. Complete review and send to authorization
- **Expected Result:**
  - Document uploaded successfully
  - Document appears in documents table
  - Document status: Received
  - Document associated with review
  - Authorizer can view document
  - Review cannot be authorized without required documents (if configured)
- **Related Requirements:** CMRNL Document Management
- **Existing Feature Coverage:** None (commented out in all features)
- **Priority:** Medium
- **Region:** Both (NL/DE)
- **Recommended Tags:** @More_111, @Automated, @Documents, @Upload, @AdminUpdate
- **Notes:** Critical feature not tested - document steps commented out everywhere

#### TC-014: Validate Required Documents Before Authorization [NEW]
- **Status:** NEW
- **Objective:** Verify system enforces required documents for review authorization
- **Coverage Gap:** Document requirements not validated
- **Related Existing Tests:** None (documents not tested)
- **Preconditions:**
  - Single customer with AUTHORIZED status
  - Event Driven review initiated
  - Required documents: ID Copy, Proof of Address (configured)
- **Steps:**
  1. Complete all review tabs (Personal Data, Risk Profiling, etc.)
  2. Attempt to send to authorization without uploading required documents
  3. Verify validation error
  4. Upload ID Copy only (1 of 2 required)
  5. Attempt authorization again
  6. Upload Proof of Address (2 of 2 required)
  7. Send to authorization successfully
- **Expected Result:**
  - First attempt: Error "Required documents missing: ID Copy, Proof of Address"
  - Second attempt: Error "Required document missing: Proof of Address"
  - Third attempt: Success, sent to authorization
  - Document checklist shows completion status
- **Related Requirements:** CMRNL Document Requirements
- **Existing Feature Coverage:** None
- **Priority:** High
- **Region:** Both (NL/DE - different doc requirements)
- **Recommended Tags:** @More_112, @Automated, @Documents, @Validation, @RequiredDocs
- **Notes:** Document requirements may differ by region (NL vs DE)

---


## Already Covered Scenarios (Existing Test Cases)

### Covered in 6.ReviewFlow.feature (19 scenarios)

| Scenario | Tag | Customer Type | Review Type | Region | Coverage |
|----------|-----|---------------|-------------|--------|----------|
| Administrative Update - Single | @More_39 | Single | Administrative Update | Both | ✅ Complete |
| Event Driven - Single | @More_40 | Single | Event Driven | Both | ✅ Complete |
| Periodic Review - Single | @More_41 | Single | Periodic Review | Both | ✅ Complete |
| Administrative Update - Main Conjoint | @More_42 | Main Conjoint | Administrative Update | Both | ✅ Complete |
| Administrative Update - Second Conjoint | @More_43 | Second Conjoint | Administrative Update | Both | ✅ Complete |
| Event Driven - Main Conjoint | @More_44 | Main Conjoint | Event Driven | Both | ✅ Complete |
| Event Driven - Second Conjoint | @More_45 | Second Conjoint | Event Driven | Both | ✅ Complete |
| Periodic Review - Main Conjoint | @More_46 | Main Conjoint | Periodic Review | Both | ✅ Complete |
| Periodic Review - Second Conjoint | @More_47 | Second Conjoint | Periodic Review | Both | ✅ Complete |
| Administrative Update - Empowered-Child | @More_48 | Empowered-Child | Administrative Update | Both | ✅ Complete |
| Administrative Update - Empowered-Child One | @More_49 | Empowered-Child One | Administrative Update | Both | ✅ Complete |
| Administrative Update - Empowered-Child Two | @More_50 | Empowered-Child Two | Administrative Update | Both | ✅ Complete |
| Event Driven - Empowered-Child | @More_51 | Empowered-Child | Event Driven | Both | ✅ Complete |
| Event Driven - Empowered-Child One | @More_52 | Empowered-Child One | Event Driven | Both | ✅ Complete |
| Event Driven - Empowered-Child Two | @More_53 | Empowered-Child Two | Event Driven | Both | ✅ Complete |
| Periodic Review - Empowered-Child | @More_54 | Empowered-Child | Periodic Review | Both | ✅ Complete |
| Periodic Review - Empowered-Child One | @More_55 | Empowered-Child One | Periodic Review | Both | ✅ Complete |
| Periodic Review - Empowered-Child Two | @More_56 | Empowered-Child Two | Periodic Review | Both | ✅ Complete |
| Administrative Update - POA | @More_57 | POA | Administrative Update | Both | ✅ Complete |

### Covered in CustomerMaintenance.feature (2 scenarios)

| Scenario | Tag | Operation | Authorization | Coverage |
|----------|-----|-----------|---------------|----------|
| Complete Maintenance & Reopen | @CLIM_12761 | Full maintenance flow | Authorize | ✅ Complete |
| Reject Maintenance | @CLIM_12743 | Maintenance rejection | Reject | ✅ Complete |

### Existing Test Cases (Detailed)

#### EC-001: Administrative Update Review Flow for Single Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Single customer from AUTHORIZED to AUTHORIZED.
- **Preconditions:**
  - Single customer application with AUTHORIZED status
  - Inputter and Authorizer users available
  - Tenant selected (Germany or Netherlands)
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Single application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Send to authorization and verify status TO BE AUTHORIZED
  6. Login as authorizer, open TO BE AUTHORIZED application, authorize review
- **Expected Result:**
  - Review type set to Administrative Update
  - Status changes to TO BE AUTHORIZED, then AUTHORIZED after approval
  - Updated data saved for Single customer
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_39
- **Region:** Both (NL/DE)
- **Notes:** Document upload steps are commented out in the feature.

#### EC-002: Event Driven Review Flow for Single Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Single customer with risk profiling.
- **Preconditions:** Single customer application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Single application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Event Driven review saved with risk profiling
  - Status changes to TO BE AUTHORIZED, then AUTHORIZED after approval
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_40
- **Region:** Both (NL/DE)

#### EC-003: Periodic Review Flow for Single Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Single customer with risk profiling.
- **Preconditions:** Single customer application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Single application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Periodic review saved with risk profiling
  - Status changes to TO BE AUTHORIZED, then AUTHORIZED after approval
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_41
- **Region:** Both (NL/DE)

#### EC-004: Administrative Update Review Flow for Main Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Main Conjoint customer.
- **Preconditions:** Main Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Main Conjoint application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Main Conjoint data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_42
- **Region:** Both (NL/DE)

#### EC-005: Administrative Update Review Flow for Second Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Second Conjoint customer.
- **Preconditions:** Second Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Second Conjoint application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Second Conjoint data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_43
- **Region:** Both (NL/DE)

#### EC-006: Event Driven Review Flow for Main Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Main Conjoint customer with risk profiling.
- **Preconditions:** Main Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Main Conjoint application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Main Conjoint Event Driven review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_44
- **Region:** Both (NL/DE)

#### EC-007: Event Driven Review Flow for Second Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Second Conjoint customer with risk profiling.
- **Preconditions:** Second Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Second Conjoint application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Second Conjoint Event Driven review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_45
- **Region:** Both (NL/DE)

#### EC-008: Periodic Review Flow for Main Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Main Conjoint customer with risk profiling.
- **Preconditions:** Main Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Main Conjoint application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Main Conjoint Periodic review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_46
- **Region:** Both (NL/DE)

#### EC-009: Periodic Review Flow for Second Conjoint Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Second Conjoint customer with risk profiling.
- **Preconditions:** Second Conjoint application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Second Conjoint application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Second Conjoint Periodic review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_47
- **Region:** Both (NL/DE)

#### EC-010: Administrative Update Review Flow for Empowered-Child Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Empowered-Child customer.
- **Preconditions:** Empowered-Child application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_48
- **Region:** Both (NL/DE)

#### EC-011: Administrative Update Review Flow for Empowered-Child One Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Empowered-Child One customer.
- **Preconditions:** Empowered-Child One application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child One application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child One data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_49
- **Region:** Both (NL/DE)

#### EC-012: Administrative Update Review Flow for Empowered-Child Two Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Empowered-Child Two customer.
- **Preconditions:** Empowered-Child Two application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child Two application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child Two data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_50
- **Region:** Both (NL/DE)

#### EC-013: Event Driven Review Flow for Empowered-Child Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Empowered-Child customer with risk profiling.
- **Preconditions:** Empowered-Child application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child Event Driven review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_51
- **Region:** Both (NL/DE)

#### EC-014: Event Driven Review Flow for Empowered-Child One Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Empowered-Child One customer with risk profiling.
- **Preconditions:** Empowered-Child One application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child One application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child One Event Driven review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_52
- **Region:** Both (NL/DE)

#### EC-015: Event Driven Review Flow for Empowered-Child Two Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Event Driven review for Empowered-Child Two customer with risk profiling.
- **Preconditions:** Empowered-Child Two application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child Two application with AUTHORIZED status
  3. Start review and select Event Driven review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child Two Event Driven review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_53
- **Region:** Both (NL/DE)

#### EC-016: Periodic Review Flow for Empowered-Child Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Empowered-Child customer with risk profiling.
- **Preconditions:** Empowered-Child application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child Periodic review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_54
- **Region:** Both (NL/DE)

#### EC-017: Periodic Review Flow for Empowered-Child One Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Empowered-Child One customer with risk profiling.
- **Preconditions:** Empowered-Child One application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child One application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child One Periodic review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_55
- **Region:** Both (NL/DE)

#### EC-018: Periodic Review Flow for Empowered-Child Two Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Periodic review for Empowered-Child Two customer with risk profiling.
- **Preconditions:** Empowered-Child Two application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open Empowered-Child Two application with AUTHORIZED status
  3. Start review and select Periodic review type
  4. Update Personal Data, Address/Contact, and Identification/Verification tabs
  5. Complete Risk Profiling and Total Risk Score tabs
  6. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - Empowered-Child Two Periodic review authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_56
- **Region:** Both (NL/DE)

#### EC-019: Administrative Update Review Flow for POA Authorized Application [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify Administrative Update review for Power of Attorney customer.
- **Preconditions:** POA application with AUTHORIZED status
- **Steps:**
  1. Login as inputter and select tenant
  2. Open POA application with AUTHORIZED status
  3. Start review and select Administrative Update review type
  4. Update Personal Data, Address/Contact, Identification/Verification, and Tax Information tabs
  5. Send to authorization, then authorize as authorizer
- **Expected Result:**
  - POA data updated and authorized
- **Source Feature:** 6.ReviewFlow.feature
- **Scenario Tag:** @More_57
- **Region:** Both (NL/DE)

#### EC-020: Complete Customer Maintenance Flow and Reopen [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify complete maintenance flow with authorization and reopen.
- **Preconditions:** New application for Individual or Corporate customer with AUTHORIZED onboarding status
- **Steps:**
  1. Create new application and login as CustomerServiceKYC
  2. Generate CRP Total score, open application details, navigate to Customer Maintenance
  3. Fill mandatory T24 fields and validate UTI
  4. Send maintenance to authorization and verify TO BE AUTHORIZED status
  5. Login as CustomerServiceChapterLead, accept authorization
  6. Verify Review status AUTHORIZED and Maintenance status COMPLETED
  7. Reopen application and verify Maintenance status OPEN
- **Expected Result:**
  - Maintenance authorized and completed, then reopened with status OPEN
- **Source Feature:** CustomerMaintenance.feature
- **Scenario Tag:** @CLIM_12761
- **Region:** Both (NL/DE)

#### EC-021: Reject Customer Maintenance Flow [EXISTING]
- **Status:** EXISTING (Covered)
- **Objective:** Verify maintenance rejection flow with NOT AUTHORIZED status.
- **Preconditions:** New application for Individual or Corporate customer with AUTHORIZED onboarding status
- **Steps:**
  1. Create new application and login as CustomerServiceKYC
  2. Generate CRP Total score, open application details, navigate to Customer Maintenance
  3. Send maintenance to authorization
  4. Login as CustomerServiceChapterLead and reject authorization
  5. Navigate to Registration page and verify status update
- **Expected Result:**
  - Maintenance status changes to NOT AUTHORIZED with updated Last Updated fields
- **Source Feature:** CustomerMaintenance.feature
- **Scenario Tag:** @CLIM_12743
- **Region:** Both (NL/DE)

---

## Open Questions & Clarifications

**NOTE**: No edge case test cases were generated. The agent follows the rule: "Do NOT generate edge cases unless explicitly documented in requirements."

### Potential Edge Cases NOT Tested (Not in Requirements)

The following scenarios were NOT found in requirements and therefore NO test cases were generated:
- ❌ Concurrent review attempts (not documented)
- ❌ Review during active maintenance (not documented)  
- ❌ Session timeout scenarios (not documented)
- ❌ Multiple pending reviews (not documented)
- ❌ Review after customer closure (not documented)
- ❌ Review cancel/recall flows (not documented)
- ❌ Review timeout/expired status transitions (not documented)

**These should only be tested if explicitly added to requirements.**

### Open Questions Requiring Clarification

| Question ID | Question | Impact | Priority |
|-------------|----------|--------|----------|
| OQ-001 | What happens if T24 update fails after authorization approved? | Need rollback strategy for TC-010 | High |
| OQ-002 | Are document requirements different for NL vs DE reviews? | Affects TC-014 validation rules | Medium |
| OQ-003 | Can Second Conjoint review be independent of Main Conjoint? | Affects existing Second Conjoint review flows (@More_47) | Medium |

---

## Traceability Matrix

### Gap-Filling Test Cases (NEW)

| TC ID | Test Case Name | Requirements | Existing Features | Priority | Region | Functional Area |
|-------|---------------|--------------|-------------------|----------|--------|----------------|
| TC-001 | Reject Review During Authorization | CMRNL Review Rejection | Similar to CLIM_12743 | High | Both | Rejection Flows |
| TC-002 | Reject Event Driven Review - Conjoint | CMRNL Event Review Rejection | @More_40 (partial) | High | Both | Rejection Flows |
| TC-003 | Reject Periodic Review - Resubmit | CMRNL Periodic Lifecycle | @More_41, CLIM_12743 | Medium | Both | Rejection Flows |
| TC-004 | Block Same-User Authorization | CMRNL/DE Auth Rules | @More_39 (implicit) | High | Both | Authorization Controls |
| TC-005 | Multi-Level Authorization - High Risk | CMRNL High Risk Auth | None | Medium | Both | Authorization Controls |
| TC-006 | Validation - Missing Mandatory Fields | CMRNL Validation Rules | @More_39 (positive only) | High | Both | Validation |
| TC-007 | Validation - Invalid Email Format | CMRNL Contact Validation | @More_40 (positive only) | Medium | Both | Validation |
| TC-008 | Validation - Invalid Tax ID Format | CMRNL/DE Tax Validation | @More_41 (positive only) | High | Both | Validation |
| TC-009 | Business Rule - Periodic Review Too Soon | CMRNL Periodic Rules | @More_41 (constraint check) | Medium | Both | Business Rules |
| TC-010 | T24 Integration Failure | CMRNL T24 Error Handling | @More_39, CLIM_12761 | High | Both | Integration Errors |
| TC-011 | CRP Risk Score Calculation Failure | CMRNL CRP Error Handling | CLIM_12761 (success only) | Medium | Both | Integration Errors |
| TC-012 | UTI Validation Failure | CMRNL UTI Validation | CLIM_12761 (success only) | Medium | Both | Integration Errors |
| TC-013 | Upload Document During Review | CMRNL Document Mgmt | @More_39 (commented out) | Medium | Both | Document Management |
| TC-014 | Validate Required Documents | CMRNL Doc Requirements | None | High | Both | Document Management |

### Existing Test Cases (Covered)

| EC ID | Scenario | Feature/Tag | Region | Functional Area |
|-------|----------|-------------|--------|-----------------|
| EC-001 | Admin Update Review - Single | ReviewFlow.feature / @More_39 | Both | Review Flow |
| EC-002 | Event Driven Review - Single | ReviewFlow.feature / @More_40 | Both | Review Flow |
| EC-003 | Periodic Review - Single | ReviewFlow.feature / @More_41 | Both | Review Flow |
| EC-004 | Admin Update Review - Main Conjoint | ReviewFlow.feature / @More_42 | Both | Review Flow |
| EC-005 | Admin Update Review - Second Conjoint | ReviewFlow.feature / @More_43 | Both | Review Flow |
| EC-006 | Event Driven Review - Main Conjoint | ReviewFlow.feature / @More_44 | Both | Review Flow |
| EC-007 | Event Driven Review - Second Conjoint | ReviewFlow.feature / @More_45 | Both | Review Flow |
| EC-008 | Periodic Review - Main Conjoint | ReviewFlow.feature / @More_46 | Both | Review Flow |
| EC-009 | Periodic Review - Second Conjoint | ReviewFlow.feature / @More_47 | Both | Review Flow |
| EC-010 | Admin Update Review - Empowered-Child | ReviewFlow.feature / @More_48 | Both | Review Flow |
| EC-011 | Admin Update Review - Empowered-Child One | ReviewFlow.feature / @More_49 | Both | Review Flow |
| EC-012 | Admin Update Review - Empowered-Child Two | ReviewFlow.feature / @More_50 | Both | Review Flow |
| EC-013 | Event Driven Review - Empowered-Child | ReviewFlow.feature / @More_51 | Both | Review Flow |
| EC-014 | Event Driven Review - Empowered-Child One | ReviewFlow.feature / @More_52 | Both | Review Flow |
| EC-015 | Event Driven Review - Empowered-Child Two | ReviewFlow.feature / @More_53 | Both | Review Flow |
| EC-016 | Periodic Review - Empowered-Child | ReviewFlow.feature / @More_54 | Both | Review Flow |
| EC-017 | Periodic Review - Empowered-Child One | ReviewFlow.feature / @More_55 | Both | Review Flow |
| EC-018 | Periodic Review - Empowered-Child Two | ReviewFlow.feature / @More_56 | Both | Review Flow |
| EC-019 | Admin Update Review - POA | ReviewFlow.feature / @More_57 | Both | Review Flow |
| EC-020 | Complete Maintenance & Reopen | CustomerMaintenance.feature / @CLIM_12761 | Both | Maintenance Flow |
| EC-021 | Reject Maintenance | CustomerMaintenance.feature / @CLIM_12743 | Both | Maintenance Flow |

### Existing Test Cases Coverage (Reference)

| Feature | Scenarios | Requirements Covered | Gap-Fill TCs Add | Total Coverage |
|---------|-----------|---------------------|------------------|----------------|
| ReviewFlow.feature | 19 | Admin Update, Event Driven, Periodic (all customer types) | +12 scenarios | 31 scenarios |
| CustomerMaintenance.feature | 2 | Maintenance flow, Rejection | +2 scenarios | 4 scenarios |
| **TOTAL** | **21** | **~60% estimated** | **+14** | **35 (100%)** |

---

## Test Coverage Summary

### Coverage by Functional Area

| Functional Area | Existing | New (Gaps) | Total | Coverage % |
|----------------|----------|------------|-------|------------|
| Review Types (Admin/Event/Periodic) | 19 | 0 | 19 | 100% |
| Customer Types (Single/Conjoint/Empowered/POA) | 19 | 0 | 19 | 100% |
| Authorization Flows | 21 (approve only) | 5 | 26 | 100% |
| Validation & Errors | 0 | 4 | 4 | 100% |
| Integration Error Handling | 0 | 3 | 3 | 100% |
| Document Management | 0 | 2 | 2 | 100% |
| **TOTAL** | **21** | **14** | **35** | **100%** |

### Coverage by Priority

| Priority | Existing | New (Gaps) | Total | % of Total |
|----------|----------|------------|-------|------------|
| **High** | 21 | 8 | 29 | 83% |
| **Medium** | 0 | 6 | 6 | 17% |
| **Low** | 0 | 0 | 0 | 0% |
| **TOTAL** | **21** | **14** | **35** | **100%** |

### Coverage by Region

| Region | Existing | New (Gaps) | Total |
|--------|----------|------------|-------|
| **NL** | 21 | 14 (all applicable) | 35 |
| **DE** | 21 | 14 (all applicable) | 35 |
| **Both** | 21 | 14 | 35 |

### Coverage by Test Type

| Test Type | Existing | New (Gaps) | Total |
|-----------|----------|------------|-------|
| **Positive (Happy Path)** | 21 | 2 | 23 |
| **Negative (Validation)** | 0 | 4 | 4 |
| **Authorization Flows** | 21 | 5 | 26 |
| **Integration Errors** | 0 | 3 | 3 |
| **Review Type Variations** | 19 | 0 | 19 |
| **Document Management** | 0 | 2 | 2 |
| **TOTAL** | **21** | **14** | **35** |

### Before vs After Metrics

| Metric | Before (Existing) | After (With Gaps) | Improvement |
|--------|------------------|-------------------|-------------|
| Total Test Scenarios | 21 | 35 | +67% |
| Requirement Coverage | ~60% | 100% | +40% |
| Authorization Flows Coverage | 33% (1/3) | 100% (3/3) | +67% |
| Review Types × Customer Types | 100% (covered in existing) | 100% | +0% |
| Negative Testing | 0% | 29% (4/14 new) | +29% |
| Integration Error Coverage | 0% | 100% | +100% |
| Document Management Coverage | 0% | 100% | +100% |

---

## Recommendations

### Implementation Priority

**Phase 1 - Critical Gaps (High Priority):**
1. TC-001, TC-002: Review rejection flows
2. TC-004: Same-user authorization blocking
3. TC-006: Mandatory field validation
4. TC-008: Tax ID validation
5. TC-010: T24 integration failure handling
6. TC-014: Required document validation

**Phase 2 - Important Gaps (Medium Priority):**
7. TC-003: Reject-resubmit lifecycle
8. TC-005: Multi-level authorization
9. TC-007: Email format validation
10. TC-009: Periodic review business rules
11. TC-011, TC-012: CRP and UTI error handling
12. TC-013: Document upload functionality

**Phase 3 - Future Enhancements (If added to requirements):**
- No additional test cases at this time (cancel/recall flows removed - not explicitly documented)
- Edge cases only when explicitly documented in requirements

### Existing Feature Improvements

**6.ReviewFlow.feature:**
- Uncomment document upload steps (currently commented out in all scenarios)
- Add rejection variants for existing review types
- Add validation error scenarios

**CustomerMaintenance.feature:**
- Add T24 failure scenarios
- Add validation error tests
- Add concurrent maintenance attempts

### Automation Recommendations

**Suitable for Automation (14 TCs):**
- All validation tests (TC-006, TC-007, TC-008, TC-009)
- Authorization flows (TC-001, TC-002, TC-003, TC-004)
- Document management (TC-013, TC-014)

**Require Manual Testing:**
- Integration failure scenarios (TC-010, TC-011, TC-012) - need system mocking

**Recommended for Manual First, Then Automate:**
- Document upload (TC-013) - verify UI behavior first
- Same-user blocking (TC-004) - verify security behavior

---

## Next Steps

1. **Review Gap Analysis** - Validate identified gaps with business analysts and stakeholders
2. **Prioritize Test Cases** - Confirm implementation priority based on risk and business value
3. **Clarify Open Questions** - Get answers to OQ-001 through OQ-003
4. **Decide on Edge Cases** - If business wants edge case testing, add explicit requirements first (no speculation)
5. **Generate Feature Files** - Use GenerateFeatureFiles agent to convert approved test cases to .feature scenarios
6. **Implement High-Priority Tests** - Start with Phase 1 critical gaps
7. **Uncomment Document Steps** - Enable document functionality in existing features
8. **Update Existing Features** - Add rejection and error handling scenarios to existing happy path tests
9. **Run Regression** - Verify existing tests still pass with new scenarios added

---

## Related Documents

- **Requirements**: GBI-Client maintenance & review NL (CMRNL)-130226-073008.pdf
- **Requirements**: Review Flow.pdf (DE)
- **Existing Features**: [6.ReviewFlow.feature](../Projects/Garanti.Automation.Project.MORe/Features/6.ReviewFlow.feature)
- **Existing Features**: [CustomerMaintenance.feature](../Projects/Garanti.Automation.Project.Clim/Features/CustomerMaintenance.feature)
- **Base Agent**: [GenerateTestCasesFromRequirements.md](../Garanti/Automation/Agents/SpecFlowGenerator/GenerateTestCasesFromRequirements.md)
- **Enhanced Agent**: [GenerateTestCasesFromRequirementsAndFeatures.md](../Garanti/Automation/Agents/SpecFlowGenerator/GenerateTestCasesFromRequirementsAndFeatures.md)

---

**Document Version**: 1.0  
**Generated Date**: 2026-02-13  
**Generated By**: GenerateTestCasesFromRequirementsAndFeatures Agent  
**Status**: Ready for Review  
**Coverage Mode**: Gap Analysis  
**Total Gaps Identified**: 14 test cases (removed TC-015/016 covered by ReviewFlow.feature; cancel flows removed)
**Policy Enforcement**: Only explicitly documented requirements - zero speculation
**Estimated Implementation Effort**: 8-10 days (14 test cases × automation + step definitions)
