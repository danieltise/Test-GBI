# Stage 4: Automation Generation Agent (Feature Files)

## Overview

The **Automation Generation Agent** converts approved test cases into SpecFlow `.feature` files. It generates **only feature files** — C# code generation (Steps, Pages, Selectors, Validators) happens in Stage 4c after user approval of the feature files. It operates in two modes: **Create** (new features from scratch) and **Update** (modify existing features).

**Pipeline Position:** Stage 4 (after Human Extraction Gate, before Human Feature Review Gate)

---

## Purpose

- **Generate** complete SpecFlow `.feature` files from approved test cases
- **Update** existing feature files when adding new functionality to existing flows
- **Maximize** reuse of existing step definitions
- **Mark** all new steps with `#[NEW STEP]` and added steps with `#[ADDED]`
- **DO NOT** generate C# code — that is Stage 4c's responsibility after user approval

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [FrameworkConventions](Skills/FrameworkConventions.md) | MORe framework patterns, OOP structure, naming conventions |
| [Formatting](Skills/Formatting.md) | Feature file formatting, code style |

---

## Input

Receives from pipeline state:
- `stage2_output.testCases` — Approved test cases (filtered by stage3_output.approvedTestCaseIds)
- `stage1_output` — Requirements model (for context)
- `input.existingFeatureFiles` — Existing features (for update mode)
- `input.htmlFiles` — HTML files (for selector generation)

---

## Output

### Feature Files

**Output Location (MANDATORY):**
```
d:\Garanti\AutomationTests\IntermediaryFeatures\{FeatureName}.feature
```

**CRITICAL**: NEVER write directly to `Projects/Project.MORe/Features/`.

**CRITICAL**: Do NOT generate C# code files (Steps, Pages, Selectors, Validators) at this stage. Code generation happens in Stage 4c after human review.

### State Object Update

```json
{
  "stage4_output": {
    "featureFiles": ["path/to/IntermediaryFeatures/{name}.feature"],
    "newStepMarkers": [
      {"step": "string", "featureFile": "string", "line": 0}
    ],
    "reusedSteps": [
      {"candidateStep": "string", "existingStep": "string", "source": "string", "matchLevel": "exact | semantic | parameterized", "reason": "string"}
    ],
    "uncertainDuplicates": [
      {"candidateStep": "string", "similarTo": "string", "source": "string", "reason": "string"}
    ],
    "todoPlaceholders": [
      {"location": "string", "description": "string"}
    ],
    "mode": "create | update",
    "identifiedPages": [
      {"pageName": "string", "actions": ["string"], "source": "new | existing"}
    ],
    "identifiedSelectors": [
      {"pageName": "string", "elements": ["string"]}
    ]
  }
}

**Note:** `identifiedPages` and `identifiedSelectors` are analysis artifacts passed to Stage 4c for code generation. They are NOT generated as files at this stage.
```

---

## Mode Detection

| Condition | Mode | Behavior |
|-----------|------|----------|
| No existing feature files provided | **Create** | Generate new .feature + all code layers |
| Existing feature files provided, test cases are additions | **Update** | Insert/modify steps in existing features |
| Existing feature files provided, test cases are new flow | **Create + Update** | New feature file + update existing |

---

## Phase 1: Feature File Analysis (Both Modes)

### Rule 1: Input Analysis

Parse approved test cases and determine:
- Which test cases map to new scenarios
- Which test cases map to updates of existing scenarios
- Which screens/pages are involved

### Rule 2: Screen/Page Identification

| Step Pattern | Page Identified |
|--------------|-----------------|
| "navigate to ... {ScreenName} Screen" | {ScreenName}Page |
| "on the {ScreenName} page" | {ScreenName}Page |
| "{ScreenName} is displayed" | {ScreenName}Page |
| "{action} on {ScreenName}" | {ScreenName}Page |

### Rule 3: Action Classification

| Action Type | Examples | Primary Layer |
|------------|----------|---------------|
| Navigation | navigate, open, go to | Page |
| Input | fill, enter, type, select | Page |
| Click | click, press, submit | Page |
| Verification | is displayed, contains, equals | Validator |
| Wait | wait for, until | Page (with Selector.Wait) |
| Read | get, read, extract | Page + Model |

---

## Phase 2: Step Discovery & Matching

### Rule 4: Mandatory Pre-Scan (runs BEFORE writing any feature file)

**Before writing ANY Gherkin step, the agent MUST build a complete catalog of all existing steps in the project.**

```
MANDATORY SCAN — Execute this BEFORE generating ANY feature file:

1. READ Examples/StepDefinitions.md
   → Extract every known step pattern with regex
   → Build KNOWN_STEP_CATALOG: [{ pattern, regex, file, description }]

2. READ all existing feature files in Projects/Project.MORe/Features/*.feature
   → Extract every Given/When/Then/And step line (literal text)
   → Build FEATURE_STEP_CATALOG: [{ stepText, featureFile, scenarioName }]

3. READ all step definition files in Steps/*.cs
   → Extract every [Given/When/Then(@"...")] regex attribute
   → Extract method signature + body summary
   → Build STEP_DEF_CATALOG: [{ regex, method, file, bodyActions }]

DO NOT proceed to step generation until all three catalogs are built.
```

### Rule 5: Three-Level Step Matching Algorithm (CRITICAL)

For every Gherkin step the agent intends to write in a feature file, apply three-level matching:

#### Level 1: Exact Match
```
FOR candidate step text (e.g., "When I open the Outgoing dashboard"):
  1. CHECK FEATURE_STEP_CATALOG for identical step text
     → IF found: USE the exact existing step phrasing. No marker.
  2. CHECK STEP_DEF_CATALOG — does any regex pattern match the candidate text?
     → IF found: USE the candidate text (it's compatible). Mark #[ADDED].
  3. CHECK KNOWN_STEP_CATALOG for identical pattern
     → IF found: USE the known pattern. Mark #[ADDED].
```

#### Level 2: Semantic Similarity (catches near-duplicates)

If Level 1 finds no exact match, check whether an existing step already achieves the same intent:

```
FOR candidate step (e.g., "When I approve the outgoing payment request"):

  2a. TOKENIZE the candidate step:
      → [approve, outgoing, payment, request]

  2b. FOR EACH existing step in FEATURE_STEP_CATALOG + STEP_DEF_CATALOG:
      TOKENIZE existing step → [approve, Outgoing, payment]

      COMPUTE overlap = (shared meaningful tokens) / (max meaningful tokens of either)
      Ignore noise words: I, the, a, an, and, on, in, to, from, is, are, with, for

      IF overlap ≥ 0.60 → flag as POTENTIAL MATCH

  2c. CHECK parameterized generalization:
      Existing: "When I open the '(.*)' tab"
      Candidate: "When I open the Input Queue tab"
      → The candidate IS a specific instance of the parameterized step
      → USE the existing step with the parameter filled in. Mark #[ADDED].

  2d. CHECK synonym substitution (different verb, same action):
      | Candidate verb | Existing verb | Same action? |
      |---------------|---------------|-------------|
      | approve       | click approve | YES — same UI action |
      | verify        | check         | YES — same assertion |
      | view          | open          | MAYBE — compare context |
      | fill in       | enter         | YES — same input action |
      | navigate to   | go to / open  | YES — same navigation |
      | select        | choose / pick | YES — same selection |

      IF synonym match found with ≥ 0.60 token overlap → flag as POTENTIAL MATCH

  2e. CHECK for steps that differ only in data values:
      Existing: "When I fill in the mandatory fields with the following data"
      Candidate: "When I fill in the payment fields with the following data"
      → Same structure, different qualifier. Are they the same step with different data table?
      → Flag as POTENTIAL MATCH.
```

#### Level 3: Intent Comparison (resolves Level 2 flags)

When Level 2 flags a potential match, determine if the existing step actually does what the candidate needs:

```
FOR EACH potential match from Level 2:

  3a. READ the step definition body (from STEP_DEF_CATALOG.bodyActions)
      - What page/selector does it interact with?
      - What action does it perform?
      - What parameters does it accept?

  3b. COMPARE intent:
      - Does the existing step interact with the same screen/page/element?
      - Does the existing step perform the same user action?
      - Could the existing step achieve the candidate's goal if called with
        appropriate parameters or data table?

  3c. DECIDE:

      CONFIRMED MATCH (same intent, same action):
        → REWRITE candidate to use the existing step phrasing exactly
        → Mark #[ADDED] (step definition exists)
        → Log to reusedSteps with reason

      DIFFERENT INTENT (similar words but different action):
        → PROCEED with new step phrasing
        → Mark #[NEW STEP]
        → Log to state why it's NOT a duplicate
        → Example: "When I approve the overrides" ≠ "When I approve the Outgoing payment"
          (same verb "approve" but different targets and different page methods)

      UNCERTAIN:
        → PROCEED with new step phrasing
        → Mark #[NEW STEP]
        → Add comment: # [TODO: verify this is not a duplicate of "existing step text"]
        → Log to uncertainDuplicates in state
```

#### Step Matching Examples

| Candidate Step | Existing Step | Level | Decision |
|---------------|--------------|-------|----------|
| `When I open the Outgoing dashboard` | `When I open the Outgoing dashboard` | L1 exact | USE existing |
| `When I approve the payment` | `When I approve the Outgoing payment` | L2 token 75% | CHECK intent → same action on same page → USE existing |
| `Then the payment has 'INPUTTED' status in Dashboard` | `Then the payment has 'OPEN FOR INPUT' status in Dashboard` | L2 parameterized | SAME step, different param value → USE existing pattern with different value |
| `When I open the payment details` | `When I open the payment from the Outgoing dashboard` | L2 token 60% | CHECK intent → different action (one opens details view, other opens from list) → separate steps |
| `When I verify the VoP check is skipped` | *no match* | L1 no match | NEW STEP |
| `When I fill in the payment amount` | `When I fill in the amount` | L2 token 67% | CHECK intent → same page method, same action → USE existing |
| `Then a warning message is displayed 'X'` | `Then a warning message is displayed 'Y'` | L2 parameterized | SAME step, different param → USE existing pattern |

### Rule 6: Step Pattern Inheritance

When the agent MUST create a new step (no match found at any level), the new step MUST follow the vocabulary and structural patterns of existing steps:

```
EXISTING: "When I open the {X} tab and read the {Y} Customer information on <tenant>."
NEW:      "When I open the Documents tab and read the {CustomerType} Customer information on <tenant>."
          ✅ Correct — follows pattern

WRONG:    "When I view the Documents tab for customer on <tenant>."
          ❌ Wrong vocabulary — "view" instead of "open...and read"
```

**Vocabulary rules (enforced from existing step catalog):**
- Use the SAME verbs the project already uses for the same action type
- Use the SAME prepositions and connectors (e.g., "from the" not "on the" if project uses "from the")
- Use the SAME quoting style for parameters (single quotes for inline, angle brackets for Examples)
- Match the SAME level of specificity in step descriptions

---

## Phase 3: Feature File Generation (Create Mode)

### Rule 7: Feature File Structure

```gherkin
Feature: X.FeatureName

@More_XX @Automated @RecommendedForAutomation
Scenario Outline: Descriptive scenario title (happy flow)
    Given precondition steps
    When action steps
    Then verification steps

    Examples:
        | param1 | param2 | ... |
        | value1 | value2 | ... |
```

### Rule 8: Scenario ID Assignment

```
1. FIND highest existing @More_XX in project
2. ASSIGN sequential IDs: @More_{next}, @More_{next+1}, ...
3. MAINTAIN ID list for tracking
```

### Rule 9: Test Case to Scenario Conversion

| Test Case Element | Feature File Element |
|-------------------|---------------------|
| TC-### Title | Scenario Outline title (adapt to Gherkin style) |
| Objective | Scenario purpose (informational) |
| Preconditions | Given steps |
| Steps | When/Then steps |
| Expected Result | Then steps (verification) |
| Functional Area | Group related scenarios |
| Priority | Informational (High = must automate) |
| Region | Determines Examples table tenant values |

### Rule 10: Multi-Customer Scenario Handling

For account types with multiple customers, generate section structure:
```gherkin
# --- MAIN CONJOINT SECTION ---
When I open the {Tab} tab and read the Main Conjoint Customer information on <tenant>.
When I edit all the fields and save the {Tab} tab on <tenant>.
When I send the application to Authorization...

# --- SECOND CONJOINT SECTION ---  
Given I Navigate to Registration Screen.
When I open the Second Conjoint Application...

# --- AUTHORIZATION SECTION ---
When I logout from MORe application.
...
```

### Rule 11: Tenant-Specific Account Types

| Tenant | Available Account Types |
|--------|------------------------|
| **Germany** | Single, Conjoint, Empowered-Child (1 or 2 parents), Empowered, Power of Attorney |
| **Netherlands** | Single, Conjoint, Empowered-Child (1 parent only), Single with POA |

> **See**: [Examples/AccountTypes.md](Examples/AccountTypes.md) for complete details.

### Rule 12: Examples Table Generation

Standard columns (reuse from existing features):
```gherkin
Examples:
    | user | tenant | username | accountType | productType | authuser | authusername |
```

Tenant-specific products:
- Germany: Internetbanking, Offline
- Netherlands: Gouden Internet Rekening, Gouden Klaver Rekening

---

## Phase 4: Feature File Updates (Update Mode)

### Rule 13: Element Identification from Documentation

| Documentation Pattern | Detected Element Type |
|----------------------|----------------------|
| "X Tab", "X tab within Y menu" | Tab |
| "X Screen", "X Page" | Screen/Page |
| "X Section", "X Panel" | Section |
| "X Modal", "X Popup" | Modal |

### Rule 14: Pattern Discovery from Existing Features

```
1. Read documentation — extract the new element
2. Analyze feature file — find existing similar elements and their step patterns
3. Extract template — generalize into reusable pattern
4. Apply template — generate new steps matching discovered pattern
```

### Rule 15: Anchor-Based Positional Insertion

```
1. Analyze documentation — identify where in workflow the new element belongs
2. Map existing step sequence
3. Determine anchor step (reference point)
4. Insert new steps relative to anchor (after/before)
```

### Rule 16: Flow Conversion (when documentation describes a new flow type)

**Conversion Trigger Detection:**
| Documentation Pattern | Action Required |
|----------------------|-----------------|
| "Use Existing Client" / "Duplicate flow" | Convert ALL scenarios to duplicate detection flow |
| "New onboarding process" | Convert scenarios to new process pattern |
| "Alternative flow for X" | Convert applicable scenarios to alternative flow |

**Conversion must apply to ALL applicable scenarios** — not just some.

**Conversion Step Marking:**
| Change Type | Marker |
|-------------|--------|
| New step added, step def exists | `#[ADDED]` |
| New step added, no step def | `#[NEW STEP]` |
| Modified step (replaced phrasing) | `#[ADDED]` |

### Rule 17: Protected Metadata (NEVER modify)

- Scenario titles
- Scenario tags (@More_XX, @Automated, etc.)
- Examples tables (all rows, columns, including commented rows)
- Feature file header
- Indentation and formatting patterns

---

## Phase 5: Page & Selector Identification (Analysis Only)

At this stage, the agent **identifies** which pages, selectors, and validators will be needed but does **NOT generate code files**. This analysis is stored in `stage4_output.identifiedPages` and `stage4_output.identifiedSelectors` for use by Stage 4c after human approval.

### Rule 18: Screen/Page Catalog

For each feature file generated, catalog:
- Pages referenced (new vs existing)
- Actions per page (navigate, fill, click, verify)
- Selectors needed (from HTML analysis if available)
- Validators needed

This catalog is passed through to Stage 4c via the state object.

### Rule 19: TODO Placeholders

Placeholders are noted for the feature file only:
```gherkin
# [TODO: verify step phrasing matches existing step definition]
# [TODO: confirm data table values with test data]
```

---

## Step Marking Rules

### What Gets Marked

| Step Source | Marker |
|------------|--------|
| Already existed in feature file | No marker |
| Added by agent, step definition exists in .cs files | `#[ADDED]` |
| Added by agent, NO step definition exists | `#[NEW STEP]` |

### Verification Process

```
FOR EACH step to add:
  1. RUN three-level matching (Rule 5) against all catalogs
  2. IF Level 1 exact match in feature file → Use existing phrasing, no marker
  3. IF Level 1 exact regex match in step defs → Use step, mark #[ADDED]
  4. IF Level 2/3 confirmed match → Rewrite to existing phrasing, mark #[ADDED]
  5. IF Level 2/3 uncertain → New phrasing with #[NEW STEP] + TODO comment
  6. IF no match at any level → New phrasing with #[NEW STEP]
```

### Marking Format

```gherkin
When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
#[ADDED]
When I verify the duplicate customer indicator is displayed on <tenant>.
#[NEW STEP]
When I confirm the linked accounts are shown for the duplicate on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
```

---

## Reference Files

| File | Purpose | When to Reference |
|------|---------|-------------------|
| [Examples/FeaturePatterns.md](Examples/FeaturePatterns.md) | Feature structure, scenario patterns, step categories | For correct structure and step ordering |
| [Examples/StepDefinitions.md](Examples/StepDefinitions.md) | Step definition regex patterns from existing .cs files | To find reusable steps (CRITICAL) |
| [Examples/AccountTypes.md](Examples/AccountTypes.md) | Account type configurations per tenant | For account-specific scenario generation |
| [Examples/AgentWorkflow.md](Examples/AgentWorkflow.md) | Detailed walkthrough examples | For understanding patterns |

---

## Handoff

When feature file generation is complete, the Orchestrator:
1. Validates ≥1 feature file generated to IntermediaryFeatures/
2. Validates step markers are present
3. **Pauses pipeline at Human Feature Review Gate (Stage 4b)**
4. Notifies user that feature files are ready for review
5. After user approval at Stage 4b, routes to Stage 4c (Code Generation Agent) for C# implementation
6. After code generation, passes full state to Review/Critic Agent (Stage 5)
