# MT101/pain.001 Origin - POM Changes Test Cases

**Document Purpose**: Test case generation for MT101 and pain.001 origin payment processing changes in POM, covering T24 FT webservice changes, override rules, VoP exclusions, processing timers, IPR confirmation mails, pre-TR alerts, non-EUR blocking, outside business hours logic, and new field requirements.

**Scope**: NL (Netherlands)  
**Coverage Mode**: Full  
**Edge Case Policy**: NO speculative edge cases — only explicitly documented scenarios  
**Project**: Project.POM  

**Source Documents Analyzed**:
- Changes in T24 FT Webservices for origin MT101 (YOS-23038, YOS-23040)
- TDD Requirements (OP-195)
- IPR Confirmation Mails
- Pre-TR Alert for Future Requested Execution Date (YOS-23041, OP-925)
- Activate MT101/pain.001 Processing Timers 7/24 (OP-196)
- Changes in Override Applicability Rules (YOS-23039)
- Exclusion from VoP checks of MT101/pain.001 origin (YOS-22424, OP-881)
- Blocking non EUR SEPA and Instant payment initiations (OP-204)
- New field requirement for OTIP Input Service
- Apply Outside Business Hours logic for MT101 channel

**Analysis Date**: 2026-03-19  
**Total Test Cases**: 37  
**Agent Policy**: This analysis follows the rule "Do NOT generate scenarios unless explicitly documented in requirements." No speculative "what if" scenarios were created.

---

## Scenario-Thinking Patterns

### State Transitions Identified

| ID | Entity | From State | To State | Trigger | Evidence |
|----|--------|-----------|----------|---------|----------|
| ST-001 | MT101 SEPA Payment | PENDING | INPUTTED | POM sends Input Request with value date to T24 | "POM does not send either debit or credit value date" / "POM sends this future date to T24" |
| ST-002 | MT101 SEPA Payment | INPUTTED | AUTHORIZED | FO Approves; T24 returns adjusted value date | "POM does not update value date given in SEPA Authorization by T24 so also need to change this" |
| ST-003 | MT101 Instant Payment | PENDING | INPUTTED | POM sends debit/credit value date for OTIP to T24 | "POM has to send debit and credit value date as the date that we have in POM" |
| ST-004 | MT101/pain.001 Payment | PENDING | PRE-TR ALERT | Requested execution date is future | "stop payment before creating FT which will be very similar TR alert" |
| ST-005 | MT101 Non-EUR Payment | PENDING | PRE-TR ALERT | Debit account currency is not EUR for SEPA/Instant | "POM will raise a pre-TR Alert that this request is not possible" |
| ST-006 | MT101 Non-EUR Payment | PRE-TR ALERT | INPUTTED | PS User approves the alert | "PS User can approve it so create FT with the applied rate conversion" |

### Integration Points Identified

| ID | Source | Target | Direction | Trigger | Evidence |
|----|--------|--------|-----------|---------|----------|
| INT-001 | POM | T24 | Outbound | SEPA FT Input Request | "POM behaves differently in case if field 30-Requested execution date is today or not" |
| INT-002 | T24 | POM | Inbound | SEPA Authorization response with adjusted value date | "T24 again adjusts value date and sends this in Authorization request" |
| INT-003 | POM | T24 | Outbound | Instant Payment OTIP Input Request with value date | "POM has to send debit and credit value date" |
| INT-004 | POM | Mail System | Outbound | IPR Confirmation Mail for MT101 origin | "We will start sending positive and negative IPR confirmation mails for the origin MT101" |
| INT-005 | Timer | POM | Inbound | Timer_ImportMT101Payments / Timer_Pain001_PaymentImport | "Activate MT101/pain.001 Processing Timers 7/24" |

### Business Rules Identified

| ID | Type | Description | Evidence |
|----|------|-------------|----------|
| BR-001 | conditional_logic | If SEPA and requested execution date = today → do not send value date to T24 | "If it is same date POM does not send either debit or credit value date" |
| BR-002 | conditional_logic | If SEPA and requested execution date = future → send future date to T24 | "If it is future date or user updates then POM sends this future date to T24" |
| BR-003 | business_constraint | POM must update value date from T24 SEPA Authorization response | "POM does not update value date... so also need to change this" |
| BR-004 | business_constraint | For MT101 OTIP, send debit/credit value date like IB channel | "Likewise IB originated IP requests, POM has to send debit and credit value date" |
| BR-005 | conditional_logic | If requested execution date > today → raise pre-TR Alert | "if this requested execution date is later than today then we need to stop payment before creating FT" |
| BR-006 | business_constraint | Ignore override rules (CREDIT/DEBIT VALUE BACKDATED, VALUE NOT A WORKING DAY, etc.) for MT101/pain.001 Instant Payments | "POM must ignore these in case if an Outgoing Instant Payment request is initiated from MT101 or pain.001" |
| BR-007 | business_constraint | Exclude VoP check for SEPA/Instant from MT101/pain.001 via BBVA BICs (BBVAESMMXXX, BBVAESMM101) | "will be excluded from VoP check in POM" |
| BR-008 | business_constraint | Block non-EUR SEPA/Instant with pre-TR Alert (non-blocking) | "SEPA/Instant payment request is from a non EUR account" |
| BR-009 | business_constraint | IPR Confirmation mails sent for MT101 origin; BBVA Pivot excluded | "Same templates... Exclude them from IPR Confirmation mail sending" |
| BR-010 | business_constraint | Map CREDITTHEIRREF field from tag 20 of MT101 | "Map from tag 20 of MT101, likewise in SEPA or OT" |
| BR-011 | business_constraint | Apply Outside Business Hours logic for MT101 channel same as IB | "Same like IB originated Outgoing IP" |
| BR-012 | business_constraint | Apply new TDD rules for MT101 Outgoing Instant Payment | "New TDD logic will be applied for them as well" |
| BR-013 | business_constraint | Processing timers active 7/24 for MT101 and pain.001 | "Activate MT101/pain.001 Processing Timers 7/24" |

### User Types Identified

| ID | Role | Entry Point | Evidence |
|----|------|-------------|----------|
| UT-001 | PS Junior | POM (Outgoing) | Existing: approves/inputs payments |
| UT-002 | PS Practice Lead | POM (Outgoing) | Existing: authorizes payments |
| UT-003 | TF3 | POM (Outgoing) | Existing: TDD alert review |
| UT-004 | System (Timer) | Timer Service | OP-196: timer imports MT101/pain.001 transactions |

---

## Test Case Coverage

### Functional Area 1: T24 FT Webservice Changes — SEPA (YOS-23038)

#### TC-001: Send SEPA Payment via MT101 with Today Value Date
- **Objective:** Verify that POM does NOT send debit or credit value date to T24 when MT101 SEPA requested execution date (Field 30) is today's date
- **Preconditions:**
  - MT101 SEPA payment is received with Field 30 = today's date
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Field 30 (Requested Execution Date): today's date
- **Steps:**
  1. Create an MT101 SEPA outgoing payment with value date = today
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Approve the Outgoing payment
  6. Verify the FT Input Request sent to T24
- **Expected Result:**
  - Payment is sent to T24 without debit or credit value date fields
  - Payment transitions to INPUTTED status
- **Related Requirements:** YOS-23038, BR-001, ST-001
- **Priority:** High
- **Region:** NL
- **Labels:** SEPA, MT101, T24Integration, ValueDate
- **Notes:** Current behavior — no value date sent for same-day

#### TC-002: Send SEPA Payment via MT101 with Future Value Date
- **Objective:** Verify that POM sends the future requested execution date as value date to T24 when MT101 SEPA Field 30 is a future date
- **Preconditions:**
  - MT101 SEPA payment is received with Field 30 = future date
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Field 30 (Requested Execution Date): future date (e.g., today + 3 business days)
- **Steps:**
  1. Create an MT101 SEPA outgoing payment with value date = future date
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Approve the Outgoing payment
  6. Verify the FT Input Request sent to T24 contains the future value date
- **Expected Result:**
  - Payment is sent to T24 with the future date as debit and credit value date
  - Payment transitions to INPUTTED status
- **Related Requirements:** YOS-23038, BR-002, ST-001
- **Priority:** High
- **Region:** NL
- **Labels:** SEPA, MT101, T24Integration, ValueDate

#### TC-003: Update Value Date from T24 SEPA Authorization Response
- **Objective:** Verify that POM updates the payment's value date when T24 returns an adjusted value date in the SEPA Authorization response
- **Preconditions:**
  - MT101 SEPA payment was sent with future value date
  - Payment is INPUTTED in T24
  - FO authorizes on a day earlier than the requested execution date
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Original Field 30: future date (e.g., Thursday)
  - Authorization date: earlier (e.g., Tuesday)
- **Steps:**
  1. Create an MT101 SEPA outgoing payment with future value date
  2. Input the payment in POM (PS Junior approves)
  3. Authorize the payment (PS Practice Lead)
  4. T24 processes authorization and returns adjusted value date
  5. Verify POM updates the payment record with the new value date from T24
- **Expected Result:**
  - POM updates the payment record with the value date returned by T24 in the Authorization response
  - Payment detail shows the adjusted value date, not the original requested date
- **Related Requirements:** YOS-23038, BR-003, ST-002, INT-002
- **Priority:** High
- **Region:** NL
- **Labels:** SEPA, MT101, T24Integration, ValueDate, Authorization

---

### Functional Area 2: T24 FT Webservice Changes — SEPA Instant (YOS-23040)

#### TC-004: Send Instant Payment via MT101 with Value Date
- **Objective:** Verify that POM sends debit and credit value date for an MT101-originated Instant Payment (OTIP) to T24, same as IB channel behavior
- **Preconditions:**
  - MT101 Instant Payment request is received
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Payment type: SEPA Instant (OTIP)
  - Origin: MT101
  - Value date: the date stored in POM
- **Steps:**
  1. Create an MT101 Instant Payment outgoing request
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Approve the Outgoing payment
  6. Verify the OTIP FT Input Request sent to T24
- **Expected Result:**
  - POM sends debit and credit value date to T24 in the OTIP Input Request
  - Value date matches the date POM holds for the payment
  - Payment transitions to INPUTTED status
- **Related Requirements:** YOS-23040, BR-004, ST-003, INT-003
- **Priority:** High
- **Region:** NL
- **Labels:** Instant, MT101, T24Integration, ValueDate, OTIP

---

### Functional Area 3: Pre-TR Alert for Future Requested Execution Date (YOS-23041, OP-925)

#### TC-005: Pre-TR Alert Raised for MT101 with Future Requested Execution Date
- **Objective:** Verify that POM raises a pre-TR alert when an MT101 payment has a requested execution date (Field 30) later than today
- **Preconditions:**
  - MT101 payment is received with Field 30 > today's date
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Origin: MT101
  - Field 30 (Requested Execution Date): future date (yymmdd format)
- **Steps:**
  1. Create an MT101 outgoing payment with requested execution date = future date
  2. Log into POM as appropriate user
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - A pre-TR alert is displayed: "Requested execution date is future value, please check if this needs to be adjusted"
  - Payment is stopped before FT creation in T24
- **Related Requirements:** YOS-23041, OP-925, BR-005, ST-004
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, PreTRAlert, ValueDate, FutureDate

#### TC-006: Pre-TR Alert Raised for pain.001 with Future Requested Execution Date
- **Objective:** Verify that POM raises a pre-TR alert when a pain.001 payment has a ReqdExctnDt later than today
- **Preconditions:**
  - pain.001 payment is received with CstmrCdtTrfInitn/PmtInf/ReqdExctnDt > today
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Origin: pain.001
  - ReqdExctnDt: future date (yyyy-mm-dd format)
- **Steps:**
  1. Create a pain.001 outgoing payment with requested execution date = future date
  2. Log into POM as appropriate user
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - A pre-TR alert is displayed: "Requested execution date is future value, please check if this needs to be adjusted"
  - Payment is stopped before FT creation in T24
- **Related Requirements:** YOS-23041, OP-925, BR-005, ST-004
- **Priority:** High
- **Region:** NL
- **Labels:** Pain001, PreTRAlert, ValueDate, FutureDate

#### TC-007: No Pre-TR Alert for MT101 with Today Requested Execution Date
- **Objective:** Verify that POM does NOT raise a pre-TR alert when MT101 requested execution date equals today
- **Preconditions:**
  - MT101 payment is received with Field 30 = today
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Origin: MT101
  - Field 30 (Requested Execution Date): today
- **Steps:**
  1. Create an MT101 outgoing payment with requested execution date = today
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Approve the Outgoing payment
- **Expected Result:**
  - No pre-TR alert for future requested execution date is displayed
  - Payment proceeds to FT creation normally
- **Related Requirements:** YOS-23041, OP-925, BR-005
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, PreTRAlert, NegativeTest

---

### Functional Area 4: Changes in Override Applicability Rules (YOS-23039)

#### TC-008: Ignore CREDIT VALUE BACKDATED Override for MT101 Instant Payment
- **Objective:** Verify that POM ignores the "CREDIT VALUE BACKDATED" T24 override for an Outgoing Instant Payment originated from MT101
- **Preconditions:**
  - MT101 Instant Payment triggers CREDIT VALUE BACKDATED override from T24
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: MT101
  - T24 override: CREDIT VALUE BACKDATED
- **Steps:**
  1. Create an MT101 Instant Payment that triggers CREDIT VALUE BACKDATED override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Approve the Outgoing payment
- **Expected Result:**
  - The CREDIT VALUE BACKDATED override is automatically ignored
  - Payment proceeds without manual override approval for this specific override
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, Override, CreditValueBackdated

#### TC-009: Ignore DEBIT VALUE BACKDATED Override for MT101 Instant Payment
- **Objective:** Verify that POM ignores the "DEBIT VALUE BACKDATED" T24 override for an Outgoing Instant Payment originated from MT101
- **Preconditions:**
  - MT101 Instant Payment triggers DEBIT VALUE BACKDATED override from T24
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: MT101
  - T24 override: DEBIT VALUE BACKDATED
- **Steps:**
  1. Create an MT101 Instant Payment that triggers DEBIT VALUE BACKDATED override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - The DEBIT VALUE BACKDATED override is automatically ignored
  - Payment proceeds without manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, Override, DebitValueBackdated

#### TC-010: Ignore VALUE NOT A WORKING DAY Override for MT101 Instant Payment
- **Objective:** Verify that POM ignores the "VALUE NOT A WORKING DAY" T24 override for an MT101 Instant Payment
- **Preconditions:**
  - MT101 Instant Payment triggers VALUE NOT A WORKING DAY override from T24
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: MT101
  - T24 override: VALUE NOT A WORKING DAY
- **Steps:**
  1. Create an MT101 Instant Payment that triggers VALUE NOT A WORKING DAY override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - The VALUE NOT A WORKING DAY override is automatically ignored
  - Payment proceeds without manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, Override, ValueNotWorkingDay

#### TC-011: Ignore DEBIT VALUE DATE LESS THAN PROCESSING DATE Override for MT101 Instant Payment
- **Objective:** Verify that POM ignores "DEBIT VALUE DATE LESS THAN PROCESSING DATE" override for an MT101 Instant Payment
- **Preconditions:**
  - MT101 Instant Payment triggers this override from T24 (due to T24 COB running before end of day)
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: MT101
  - T24 override: DEBIT VALUE DATE LESS THAN PROCESSING DATE
- **Steps:**
  1. Create an MT101 Instant Payment that triggers the override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - The override is automatically ignored
  - Payment proceeds without manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, Override, DebitValueDate

#### TC-012: Ignore CREDIT VALUE DATE LESS THAN PROCESSING DATE Override for MT101 Instant Payment
- **Objective:** Verify that POM ignores "CREDIT VALUE DATE LESS THAN PROCESSING DATE" override for an MT101 Instant Payment
- **Preconditions:**
  - MT101 Instant Payment triggers this override from T24
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: MT101
  - T24 override: CREDIT VALUE DATE LESS THAN PROCESSING DATE
- **Steps:**
  1. Create an MT101 Instant Payment that triggers the override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - The override is automatically ignored
  - Payment proceeds without manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, Override, CreditValueDate

#### TC-013: Ignore Override Rules for pain.001 Instant Payment
- **Objective:** Verify that POM ignores the same set of backdated value date overrides for pain.001-originated Instant Payments
- **Preconditions:**
  - pain.001 Instant Payment triggers backdated value overrides from T24
- **Test Data:**
  - Payment type: Instant Payment
  - Origin: pain.001
  - T24 overrides: CREDIT VALUE BACKDATED, DEBIT VALUE BACKDATED, VALUE NOT A WORKING DAY, DEBIT/CREDIT VALUE DATE LESS THAN PROCESSING DATE
- **Steps:**
  1. Create a pain.001 Instant Payment that triggers the backdated value date overrides
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - All five override types are automatically ignored for pain.001 origin
  - Payment proceeds without manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** High
- **Region:** NL
- **Labels:** Pain001, Instant, Override

#### TC-014: Override Rules NOT Ignored for Non-Instant MT101 Payment
- **Objective:** Verify that the override ignore rules only apply to Instant Payments — for SEPA or International MT101, overrides are NOT automatically ignored
- **Preconditions:**
  - MT101 SEPA (non-Instant) payment triggers CREDIT VALUE BACKDATED override
- **Test Data:**
  - Payment type: SEPA (non-Instant)
  - Origin: MT101
  - T24 override: CREDIT VALUE BACKDATED
- **Steps:**
  1. Create an MT101 SEPA payment that triggers CREDIT VALUE BACKDATED override
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - The CREDIT VALUE BACKDATED override is NOT automatically ignored
  - Payment requires manual override approval
- **Related Requirements:** YOS-23039, BR-006
- **Priority:** Medium
- **Region:** NL
- **Labels:** MT101, SEPA, Override, NegativeTest

---

### Functional Area 5: Exclusion from VoP Checks (YOS-22424, OP-881)

#### TC-015: Exclude MT101 SEPA Payment from VoP Check — BBVAESMMXXX BIC
- **Objective:** Verify that a SEPA payment originated from MT101 with sender BIC BBVAESMMXXX is excluded from VoP check
- **Preconditions:**
  - MT101 SEPA payment received with Sender BIC = BBVAESMMXXX
  - Payment is in POM Outgoing queue
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Sender BIC: BBVAESMMXXX
- **Steps:**
  1. Create an MT101 SEPA payment with sender BIC = BBVAESMMXXX
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the payment
  5. Verify VoP check is not performed
- **Expected Result:**
  - Payment is processed without VoP (Verification of Payee) check
  - No VoP-related alerts or blocks are raised
- **Related Requirements:** YOS-22424, OP-881, BR-007
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, SEPA, VoP, BBVA

#### TC-016: Exclude MT101 Instant Payment from VoP Check — BBVAESMM101 BIC
- **Objective:** Verify that an Instant Payment originated from MT101 with sender BIC BBVAESMM101 is excluded from VoP check
- **Preconditions:**
  - MT101 Instant Payment received with Sender BIC = BBVAESMM101
- **Test Data:**
  - Payment type: SEPA Instant
  - Origin: MT101
  - Sender BIC: BBVAESMM101
- **Steps:**
  1. Create an MT101 Instant Payment with sender BIC = BBVAESMM101
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the payment
  5. Verify VoP check is not performed
- **Expected Result:**
  - Payment is processed without VoP check
  - No VoP-related alerts or blocks
- **Related Requirements:** YOS-22424, OP-881, BR-007
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, VoP, BBVA

#### TC-017: Exclude pain.001 SEPA Payment from VoP Check — BBVA Initiating Party BIC
- **Objective:** Verify that a SEPA payment from pain.001 with Initiating Party BIC (GrpHdr/InitgPty/Id/OrgId/AnyBIC) matching BBVA BIC is excluded from VoP check
- **Preconditions:**
  - pain.001 SEPA payment received with InitiatingParty AnyBIC = BBVAESMMXXX
- **Test Data:**
  - Payment type: SEPA
  - Origin: pain.001
  - Initiating Party AnyBIC: BBVAESMMXXX
- **Steps:**
  1. Create a pain.001 SEPA payment with initiating party BIC = BBVAESMMXXX
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the payment
  5. Verify VoP check is not performed
- **Expected Result:**
  - Payment is processed without VoP check
- **Related Requirements:** YOS-22424, OP-881, BR-007
- **Priority:** High
- **Region:** NL
- **Labels:** Pain001, SEPA, VoP, BBVA

#### TC-018: VoP Check Applied for MT101 with Non-BBVA BIC
- **Objective:** Verify that VoP check IS performed for MT101 SEPA/Instant payments with a non-BBVA sender BIC
- **Preconditions:**
  - MT101 SEPA payment received with Sender BIC ≠ BBVA BICs
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Sender BIC: non-BBVA BIC (e.g., INGBNL2AXXX)
- **Steps:**
  1. Create an MT101 SEPA payment with a non-BBVA sender BIC
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the payment
- **Expected Result:**
  - VoP check IS performed on the payment
  - Normal VoP flow applies
- **Related Requirements:** YOS-22424, OP-881, BR-007
- **Priority:** Medium
- **Region:** NL
- **Labels:** MT101, SEPA, VoP, NegativeTest

---

### Functional Area 6: Blocking non-EUR SEPA/Instant Payment Initiations (OP-204)

#### TC-019: Pre-TR Alert for MT101 SEPA Payment from Non-EUR Debit Account
- **Objective:** Verify that POM raises a non-blocking pre-TR alert when an MT101 SEPA payment is initiated from a non-EUR debit account
- **Preconditions:**
  - MT101 SEPA payment received
  - Debit account currency is NOT EUR (e.g., USD, GBP)
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Debit account currency: USD
- **Steps:**
  1. Create an MT101 SEPA payment with a non-EUR debit account
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - A pre-TR alert is displayed: "SEPA/Instant payment request is from a non EUR account"
  - Alert is non-blocking (PS User can still approve)
- **Related Requirements:** OP-204, BR-008, ST-005
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, SEPA, NonEUR, PreTRAlert

#### TC-020: Pre-TR Alert for MT101 Instant Payment from Non-EUR Debit Account
- **Objective:** Verify that POM raises a non-blocking pre-TR alert when an MT101 Instant Payment is initiated from a non-EUR debit account
- **Preconditions:**
  - MT101 Instant Payment received
  - Debit account currency is NOT EUR
- **Test Data:**
  - Payment type: SEPA Instant
  - Origin: MT101
  - Debit account currency: GBP
- **Steps:**
  1. Create an MT101 Instant Payment with a non-EUR debit account
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - A pre-TR alert is displayed: "SEPA/Instant payment request is from a non EUR account"
  - Alert is non-blocking
- **Related Requirements:** OP-204, BR-008, ST-005
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, NonEUR, PreTRAlert

#### TC-021: Approve Non-EUR Pre-TR Alert and Create FT with Rate Conversion
- **Objective:** Verify that PS User can approve the non-EUR pre-TR alert, and POM creates FT in T24 with the applied exchange rate conversion
- **Preconditions:**
  - MT101 SEPA payment from non-EUR debit account
  - Pre-TR alert is displayed
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Debit account currency: USD
- **Steps:**
  1. Create an MT101 SEPA payment with non-EUR debit account
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. View the pre-TR alert for non-EUR account
  5. Approve the alert
  6. Verify FT is created in T24 with rate conversion
- **Expected Result:**
  - Pre-TR alert is approved
  - FT is created in T24 with the applied rate conversion
  - Payment proceeds to INPUTTED status
- **Related Requirements:** OP-204, BR-008, ST-006
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, SEPA, NonEUR, PreTRAlert, Approval

#### TC-022: No Non-EUR Alert for MT101 SEPA Payment from EUR Debit Account
- **Objective:** Verify that no non-EUR pre-TR alert is raised when MT101 SEPA payment is from an EUR debit account
- **Preconditions:**
  - MT101 SEPA payment received
  - Debit account currency is EUR
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Debit account currency: EUR
- **Steps:**
  1. Create an MT101 SEPA payment with an EUR debit account
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard and open the payment
  4. Approve the Outgoing payment
- **Expected Result:**
  - No "SEPA/Instant payment request is from a non EUR account" alert is displayed
  - Payment proceeds normally
- **Related Requirements:** OP-204, BR-008
- **Priority:** Medium
- **Region:** NL
- **Labels:** MT101, SEPA, EUR, NegativeTest

---

### Functional Area 7: IPR Confirmation Mails

#### TC-023: Positive IPR Confirmation Mail Sent for MT101 Origin
- **Objective:** Verify that a positive IPR confirmation mail is sent for a successfully processed payment with MT101 origin
- **Preconditions:**
  - MT101 payment is processed and completed successfully
  - IPR confirmation mail sending is enabled
- **Test Data:**
  - Origin: MT101
  - Payment status: Completed successfully
- **Steps:**
  1. Create and process an MT101 outgoing payment through full approval flow
  2. Payment completes in T24 successfully
  3. Verify IPR confirmation mail is sent
- **Expected Result:**
  - A positive IPR confirmation mail is sent
  - Same template as existing IPR confirmation mails is used
  - Same sender/receiver configuration applies
- **Related Requirements:** IPR Confirmation Mails doc, BR-009, INT-004
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, IPR, ConfirmationMail, Positive

#### TC-024: Negative IPR Confirmation Mail Sent for MT101 Origin
- **Objective:** Verify that a negative IPR confirmation mail is sent for a failed/rejected payment with MT101 origin
- **Preconditions:**
  - MT101 payment is processed but results in failure/rejection
  - IPR confirmation mail sending is enabled
- **Test Data:**
  - Origin: MT101
  - Payment status: Failed/Rejected
- **Steps:**
  1. Create an MT101 outgoing payment
  2. Payment fails or is rejected during processing
  3. Verify IPR confirmation mail is sent
- **Expected Result:**
  - A negative IPR confirmation mail is sent
  - Same template as existing negative IPR confirmation mails is used
- **Related Requirements:** IPR Confirmation Mails doc, BR-009, INT-004
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, IPR, ConfirmationMail, Negative

#### TC-025: Exclude BBVA Pivot Origin from IPR Confirmation Mails
- **Objective:** Verify that BBVA Pivot related Outgoing IP payments are excluded from IPR Confirmation mail sending
- **Preconditions:**
  - Outgoing Instant Payment originated from BBVA Pivot
- **Test Data:**
  - Origin: BBVA Pivot
  - Payment type: Outgoing Instant Payment
- **Steps:**
  1. Create an outgoing Instant Payment from BBVA Pivot origin
  2. Process the payment to completion
  3. Verify no IPR confirmation mail is sent
- **Expected Result:**
  - No IPR confirmation mail (positive or negative) is sent for BBVA Pivot origin
- **Related Requirements:** OP-978, BR-009
- **Priority:** Medium
- **Region:** NL
- **Labels:** BBVAPivot, IPR, ConfirmationMail, Exclusion

---

### Functional Area 8: TDD Alert — MT101 Payment Instruction Approval (OP-195)

#### TC-026: TDD Alert for MT101 Payment Instruction Needs Approval
- **Objective:** Verify that TDD alert "MT101 payment instruction needs your approval" is raised for MT101 originated payments
- **Preconditions:**
  - MT101 payment is received and processed
  - Payment reaches TDD alert evaluation
- **Test Data:**
  - Origin: MT101
  - Payment type: INTERNATIONAL / SEPA / Instant
- **Steps:**
  1. Create an MT101 outgoing payment
  2. Log into POM as TF3
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - TDD alert is displayed: "24. MT101 payment instruction needs your approval"
- **Related Requirements:** OP-195, BR-012
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, TDDAlert, Approval
- **Notes:** Already partially covered in existing OutgoingTDDAlerts.feature (TDD 24 25 scenario)

#### TC-027: TDD Alert for MT101 During Outside Business Hours
- **Objective:** Verify that the TDD alert "MT101 payment instruction needs your approval" is also applied during Outside Business Hours
- **Preconditions:**
  - MT101 payment is received during outside business hours
  - Outside Business Hours logic is active
- **Test Data:**
  - Origin: MT101
  - Time: Outside business hours
- **Steps:**
  1. Create an MT101 outgoing payment during outside business hours
  2. Log into POM as TF3
  3. Open the Outgoing dashboard
  4. Open the All Pending tab
  5. Open the payment from the dashboard
- **Expected Result:**
  - TDD alert "MT101 payment instruction needs your approval" is raised even during outside business hours
  - Threshold may be differentiated for outside business hours
- **Related Requirements:** OP-195, BR-011, BR-012
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, TDDAlert, OutsideBusinessHours

---

### Functional Area 9: Apply Outside Business Hours Logic for MT101 (OP-195 + TDD Rules)

#### TC-028: Outside Business Hours Logic Applied to MT101 Outgoing Instant Payment
- **Objective:** Verify that the Outside Business Hours concept is applied for MT101-originated Outgoing Instant Payments, same as IB-originated IP
- **Preconditions:**
  - MT101 Instant Payment is received during outside business hours
  - Outside Business Hours rules are configured
- **Test Data:**
  - Payment type: SEPA Instant
  - Origin: MT101
  - Time: Outside Business Hours
- **Steps:**
  1. Create an MT101 Instant Payment during outside business hours
  2. Log into POM as PS Junior
  3. Open the Outgoing dashboard
  4. Open the payment from the dashboard
  5. Verify OBH logic is applied
- **Expected Result:**
  - Outside Business Hours logic is applied to the payment
  - Same behavior as IB-originated Outgoing IP during outside business hours
- **Related Requirements:** Apply Outside Business Hours doc, BR-011
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, OutsideBusinessHours

#### TC-029: New TDD Rules Applied to MT101 Outgoing Instant Payment
- **Objective:** Verify that new TDD rules for Outgoing Instant Payment Transactions are applied to MT101-originated Instant Payments
- **Preconditions:**
  - MT101 Instant Payment is received
  - New TDD rules are configured
- **Test Data:**
  - Payment type: SEPA Instant
  - Origin: MT101
- **Steps:**
  1. Create an MT101 Instant Payment
  2. Process through Input → Authorization
  3. Log into POM as TF3
  4. Open the Outgoing dashboard
  5. Open the All Pending tab
  6. Open the payment from the dashboard
  7. Verify TDD rules are applied per new TDD rules configuration
- **Expected Result:**
  - New TDD rules for Outgoing Instant Payments are applied to MT101 origin
  - Same TDD logic as IB-originated Instant Payments
- **Related Requirements:** Apply Outside Business Hours doc, BR-012
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Instant, TDDRules

---

### Functional Area 10: Processing Timers 7/24 (OP-196)

#### TC-030: Timer_ImportMT101Payments Active 7/24
- **Objective:** Verify that the MT101 import timer runs 24/7 to process incoming MT101 transactions without business-hour restrictions
- **Preconditions:**
  - Timer_ImportMT101Payments is configured to run 7/24
- **Test Data:**
  - Timer: Timer_ImportMT101Payments
  - Test during: business hours and outside business hours
- **Steps:**
  1. Send an MT101 transaction during business hours
  2. Verify Timer_ImportMT101Payments picks up and imports the transaction
  3. Send an MT101 transaction outside business hours
  4. Verify Timer_ImportMT101Payments picks up and imports the transaction
- **Expected Result:**
  - Timer processes MT101 transactions regardless of time of day
  - Transactions appear in POM Outgoing queue after timer execution
- **Related Requirements:** OP-196, BR-013, INT-005
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Timer, 7x24

#### TC-031: Timer_MT101_PaymentImport Active 7/24
- **Objective:** Verify that the MT101 payment import timer runs 24/7
- **Preconditions:**
  - Timer_MT101_PaymentImport is configured to run 7/24
- **Test Data:**
  - Timer: Timer_MT101_PaymentImport
- **Steps:**
  1. Send an MT101 transaction outside business hours
  2. Verify Timer_MT101_PaymentImport picks up and processes the transaction
- **Expected Result:**
  - Timer processes transactions at any time
- **Related Requirements:** OP-196, BR-013, INT-005
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, Timer, 7x24

#### TC-032: Timer_ImportMXPayments Active 7/24 for pain.001
- **Objective:** Verify that the pain.001 MX import timer runs 24/7
- **Preconditions:**
  - Timer_ImportMXPayments is configured to run 7/24
- **Test Data:**
  - Timer: Timer_ImportMXPayments
- **Steps:**
  1. Send a pain.001 transaction outside business hours
  2. Verify Timer_ImportMXPayments picks up and imports the transaction
- **Expected Result:**
  - Timer processes pain.001 transactions at any time
  - Transactions appear in POM Outgoing queue after timer execution
- **Related Requirements:** OP-196, BR-013, INT-005
- **Priority:** High
- **Region:** NL
- **Labels:** Pain001, Timer, 7x24

#### TC-033: Timer_Pain001_PaymentImport Active 7/24
- **Objective:** Verify that the pain.001 payment import timer runs 24/7
- **Preconditions:**
  - Timer_Pain001_PaymentImport is configured to run 7/24
- **Test Data:**
  - Timer: Timer_Pain001_PaymentImport
- **Steps:**
  1. Send a pain.001 transaction outside business hours
  2. Verify Timer_Pain001_PaymentImport picks up and processes the transaction
- **Expected Result:**
  - Timer processes transactions at any time
- **Related Requirements:** OP-196, BR-013, INT-005
- **Priority:** Medium
- **Region:** NL
- **Labels:** Pain001, Timer, 7x24

#### TC-034: Immediate Timer Trigger on New MT101 Transaction
- **Objective:** Verify that when a new MT101 transaction is sent, the import timer runs immediately (similar to GBIDirect Instant Payment logic)
- **Preconditions:**
  - Immediate timer trigger logic is implemented for MT101
- **Test Data:**
  - Origin: MT101
- **Steps:**
  1. Send a new MT101 transaction
  2. Monitor timer execution
  3. Verify timer runs immediately (not waiting for scheduled cycle)
- **Expected Result:**
  - Timer is triggered immediately when new MT101 transaction arrives
  - Transaction appears in POM queue without waiting for next timer cycle
- **Related Requirements:** OP-196, BR-013
- **Priority:** Medium
- **Region:** NL
- **Labels:** MT101, Timer, ImmediateTrigger
- **Notes:** Documented as "if possible" — implementation may vary

---

### Functional Area 11: New Field — CREDITTHEIRREF for OTIP Input Service

#### TC-035: CREDITTHEIRREF Field Mapped from MT101 Tag 20
- **Objective:** Verify that the CREDITTHEIRREF field in the OTIP Input Service request is populated from tag 20 (Sender's Transaction Reference) of the MT101 message
- **Preconditions:**
  - MT101 Instant Payment is received with tag 20 populated
- **Test Data:**
  - Origin: MT101
  - Tag 20 value: e.g., "REF20250319001"
- **Steps:**
  1. Create an MT101 Instant Payment with tag 20 = "REF20250319001"
  2. Process the payment through POM
  3. Verify the OTIP Input Service request to T24
- **Expected Result:**
  - CREDITTHEIRREF field in the OTIP Input Service request = "REF20250319001" (value from tag 20)
- **Related Requirements:** New field requirement doc, BR-010
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, OTIP, CREDITTHEIRREF, FieldMapping

#### TC-036: CREDITTHEIRREF Field Mapped for SEPA Payment from MT101
- **Objective:** Verify that the CREDITTHEIRREF field is mapped from tag 20 of MT101 for SEPA (non-Instant) payment types as well
- **Preconditions:**
  - MT101 SEPA payment is received with tag 20 populated
- **Test Data:**
  - Payment type: SEPA
  - Origin: MT101
  - Tag 20 value: e.g., "SEPAREF001"
- **Steps:**
  1. Create an MT101 SEPA payment with tag 20 = "SEPAREF001"
  2. Process the payment through POM
  3. Verify the FT Input Service request to T24
- **Expected Result:**
  - CREDITTHEIRREF field = "SEPAREF001" (value from tag 20)
- **Related Requirements:** New field requirement doc, BR-010
- **Priority:** High
- **Region:** NL
- **Labels:** MT101, SEPA, CREDITTHEIRREF, FieldMapping

#### TC-037: CREDITTHEIRREF Field Mapped for International Payment from MT101
- **Objective:** Verify that the CREDITTHEIRREF field is mapped from tag 20 of MT101 for International (OT) payment types
- **Preconditions:**
  - MT101 International payment is received with tag 20 populated
- **Test Data:**
  - Payment type: INTERNATIONAL
  - Origin: MT101
  - Tag 20 value: e.g., "OTREF002"
- **Steps:**
  1. Create an MT101 International payment with tag 20 = "OTREF002"
  2. Process the payment through POM
  3. Verify the FT Input Service request to T24
- **Expected Result:**
  - CREDITTHEIRREF field = "OTREF002" (value from tag 20)
- **Related Requirements:** New field requirement doc, BR-010
- **Priority:** Medium
- **Region:** NL
- **Labels:** MT101, International, CREDITTHEIRREF, FieldMapping

---

## Documented Requirements NOT Tested

| Requirement | Reason Not Tested |
|-------------|-------------------|
| pain.001 CREDITTHEIRREF field mapping | Requirement document text is strikethrough/deleted — field mapping source for pain.001 is unresolved (InstrId, EndToEndId, or UETR unclear) |
| T24 SEPA batching behavior investigation | Document states "Need to test behaviour of T24 for SEPA cases to understand when it puts into the batch" — this is an open investigation, not a testable requirement |
| Differentiated Outside Business Hours thresholds for MT101 | Document mentions "threshold can be differentiated" but specific threshold values not documented |
| Immediate timer trigger for pain.001 | Document only mentions "same can be applicable for MT101" — pain.001 immediate trigger not explicitly confirmed |

---

## Edge Cases & Open Questions

| ID | Question | Source | Impact |
|----|----------|--------|--------|
| OQ-001 | What are the specific BBVA BICs beyond BBVAESMMXXX and BBVAESMM101? Document says "should be configurable" — is there a complete list? | Exclusion from VoP checks doc | Medium — could affect VoP exclusion coverage |
| OQ-002 | What exchange rate is used for non-EUR SEPA/Instant when PS User approves? | Blocking non-EUR doc states "T24 exchange rate not prevailing market level" — is this documented? | Medium — affects TC-021 verification |
| OQ-003 | For pain.001, which field should map to CREDITTHEIRREF? InstrId, EndToEndId, or UETR? | New field requirement doc (struck through text) | High — blocks pain.001 CREDITTHEIRREF test case |
| OQ-004 | What is the specific AIS field name alignment for CREDITTHEIRREF? | New field requirement doc: "Align with AIS on field name" | Medium — field name may change |
| OQ-005 | Should pre-TR alert for future execution date be blocking or non-blocking? | Pre-TR Alert doc describes "stop payment before creating FT" — similar to TR alert for IP | Medium — affects approval flow test design |

---

## Traceability Matrix

| Test Case | Requirements | Functional Area | Priority | Region | Test Type |
|-----------|-------------|-----------------|----------|--------|-----------|
| TC-001 | YOS-23038, BR-001 | T24 SEPA Webservices | High | NL | HappyPath |
| TC-002 | YOS-23038, BR-002 | T24 SEPA Webservices | High | NL | HappyPath |
| TC-003 | YOS-23038, BR-003 | T24 SEPA Webservices | High | NL | Integration |
| TC-004 | YOS-23040, BR-004 | T24 Instant Webservices | High | NL | HappyPath |
| TC-005 | YOS-23041, OP-925, BR-005 | Pre-TR Alert Future Date | High | NL | Validation |
| TC-006 | YOS-23041, OP-925, BR-005 | Pre-TR Alert Future Date | High | NL | Validation |
| TC-007 | YOS-23041, OP-925, BR-005 | Pre-TR Alert Future Date | High | NL | Validation |
| TC-008 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-009 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-010 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-011 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-012 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-013 | YOS-23039, BR-006 | Override Rules | High | NL | HappyPath |
| TC-014 | YOS-23039, BR-006 | Override Rules | Medium | NL | Validation |
| TC-015 | YOS-22424, OP-881, BR-007 | VoP Exclusion | High | NL | HappyPath |
| TC-016 | YOS-22424, OP-881, BR-007 | VoP Exclusion | High | NL | HappyPath |
| TC-017 | YOS-22424, OP-881, BR-007 | VoP Exclusion | High | NL | HappyPath |
| TC-018 | YOS-22424, OP-881, BR-007 | VoP Exclusion | Medium | NL | Validation |
| TC-019 | OP-204, BR-008 | Non-EUR Blocking | High | NL | Validation |
| TC-020 | OP-204, BR-008 | Non-EUR Blocking | High | NL | Validation |
| TC-021 | OP-204, BR-008 | Non-EUR Blocking | High | NL | Authorization |
| TC-022 | OP-204, BR-008 | Non-EUR Blocking | Medium | NL | Validation |
| TC-023 | IPR Mails, BR-009 | IPR Confirmation Mails | High | NL | Integration |
| TC-024 | IPR Mails, BR-009 | IPR Confirmation Mails | High | NL | Integration |
| TC-025 | OP-978, BR-009 | IPR Confirmation Mails | Medium | NL | Validation |
| TC-026 | OP-195, BR-012 | TDD Alert MT101 | High | NL | HappyPath |
| TC-027 | OP-195, BR-011, BR-012 | TDD Alert MT101 OBH | High | NL | HappyPath |
| TC-028 | OBH doc, BR-011 | Outside Business Hours | High | NL | HappyPath |
| TC-029 | OBH doc, BR-012 | TDD Rules MT101 IP | High | NL | HappyPath |
| TC-030 | OP-196, BR-013 | Processing Timers | High | NL | Integration |
| TC-031 | OP-196, BR-013 | Processing Timers | High | NL | Integration |
| TC-032 | OP-196, BR-013 | Processing Timers | High | NL | Integration |
| TC-033 | OP-196, BR-013 | Processing Timers | Medium | NL | Integration |
| TC-034 | OP-196, BR-013 | Processing Timers | Medium | NL | EdgeCase |
| TC-035 | New field doc, BR-010 | CREDITTHEIRREF Mapping | High | NL | Validation |
| TC-036 | New field doc, BR-010 | CREDITTHEIRREF Mapping | High | NL | Validation |
| TC-037 | New field doc, BR-010 | CREDITTHEIRREF Mapping | Medium | NL | Validation |

---

## Test Coverage Summary

| Metric | Value |
|--------|-------|
| **Total Test Cases** | 37 |
| **By Priority** | High: 29 (78%), Medium: 8 (22%), Low: 0 (0%) |
| **By Region** | NL: 37, DE: 0, Both: 0 |
| **By Test Type** | HappyPath: 14, Validation: 12, Integration: 7, Authorization: 1, EdgeCase: 1, UserVariant: 0 |
| **Requirements Coverage** | 10/10 requirement documents covered (100%) |
| **Open Questions** | 5 items requiring clarification |
| **NOT Tested (insufficient evidence)** | 4 items |

### Coverage by Functional Area

| Functional Area | Test Cases | Coverage |
|-----------------|-----------|----------|
| T24 SEPA Webservices (YOS-23038) | TC-001, TC-002, TC-003 | 3 TCs |
| T24 Instant Webservices (YOS-23040) | TC-004 | 1 TC |
| Pre-TR Alert Future Date (YOS-23041, OP-925) | TC-005, TC-006, TC-007 | 3 TCs |
| Override Applicability Rules (YOS-23039) | TC-008 to TC-014 | 7 TCs |
| VoP Exclusion (YOS-22424, OP-881) | TC-015 to TC-018 | 4 TCs |
| Non-EUR Blocking (OP-204) | TC-019 to TC-022 | 4 TCs |
| IPR Confirmation Mails | TC-023 to TC-025 | 3 TCs |
| TDD Alert MT101 (OP-195) | TC-026, TC-027 | 2 TCs |
| Outside Business Hours + TDD Rules | TC-028, TC-029 | 2 TCs |
| Processing Timers (OP-196) | TC-030 to TC-034 | 5 TCs |
| CREDITTHEIRREF Mapping | TC-035 to TC-037 | 3 TCs |
