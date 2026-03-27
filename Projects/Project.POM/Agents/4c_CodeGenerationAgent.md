# Stage 4c: Code Generation Agent

## Overview

The **Code Generation Agent** generates C# implementation code (Steps, Pages, Selectors, Validators) from **approved** feature files. It runs only after the user has reviewed and approved the feature files at Stage 4b.

**Pipeline Position:** Stage 4c (after Human Feature Review Gate, before Review/Critic Agent)

---

## Purpose

- **Generate** C# step definition files from approved `.feature` files
- **Generate** Page Object classes for identified screens
- **Generate** Selector classes with CSS locator strategies
- **Generate** Validator classes for assertion logic
- **Update** PagesInit.cs with new page registrations
- **Maximize** reuse of existing code — only generate what's new

---

## Skills Used

| Skill | Purpose |
|-------|---------|
| [FrameworkConventions](Skills/FrameworkConventions.md) | POM framework patterns, OOP structure, naming conventions |
| [Formatting](Skills/Formatting.md) | Code style and formatting |

---

## Input

Receives from pipeline state:
- `stage4_output.featureFiles` — Approved feature files (from IntermediaryFeatures/)
- `stage4_output.identifiedPages` — Page/screen catalog from Stage 4 analysis
- `stage4_output.identifiedSelectors` — Selector catalog from Stage 4 analysis
- `stage4_output.newStepMarkers` — Steps marked as `#[NEW STEP]` needing implementation
- `stage4b_output.userNotes` — Any user modifications or notes from feature review
- `stage4b_output.reviewedFeatureFiles` — Final approved feature file list
- `input.htmlFiles` — HTML files (for selector generation)

---

## Output

### Code Files

Code files are written directly to the project structure:
```
Projects/Project.POM/
├── Steps/{FeatureName}Steps.cs        # NEW or MODIFIED
├── Pages/{PageName}Page.cs            # NEW or MODIFIED
├── Selectors/{PageName}Selectors.cs   # NEW or MODIFIED
├── Validators/{PageName}Validators.cs # NEW or MODIFIED
└── PagesInit.cs                       # MODIFIED (add registration)
```

### State Object Update

```json
{
  "stage4c_output": {
    "codeFiles": {
      "steps": ["Steps/{name}Steps.cs"],
      "pages": ["Pages/{name}Page.cs"],
      "selectors": ["Selectors/{name}Selectors.cs"],
      "validators": ["Validators/{name}Validators.cs"],
      "pagesInitChanges": ["Added {PageName}Page registration"]
    },
    "newStepImplementations": [
      {"step": "string", "file": "string", "method": "string"}
    ],
    "reusedSteps": [
      {"step": "string", "existingFile": "string", "reason": "string"}
    ],
    "skippedGenerations": [
      {"type": "step | page_method | selector | validator | pagesinit", "name": "string", "reason": "string"}
    ],
    "todoPlaceholders": [
      {"location": "string", "description": "string"}
    ]
  }
}
```

---

## Code Generation Rules

### Rule 1: Selectors (ID-Based Priority)

**Locator Strategy Priority (from HTML analysis):**
1. `[id*='{uniqueIdPart}']` — Partial ID match (PREFERRED)
2. `[id$='{idSuffix}']` — ID suffix match
3. `[id='{exactId}']` — Exact ID match
4. `[data-{attr}='{value}']` — Data attribute (when no ID)
5. `.{class-name}` — Class-based (last resort)

```csharp
namespace Project.POM.Selectors
{
    public class {PageName}Selectors
    {
        public SingleElementSelector {ElementName}
        {
            get { return new SingleElementSelector(By.CssSelector("[id*={IdPart}]")); }
        }
    }
}
```

### Rule 2: Pages

```csharp
namespace Project.POM.Pages
{
    public class {PageName}Page : Page<{PageName}Selectors, {PageName}Validators>
    {
        public void NavigateTo{Section}() { ... }
        public void Fill{FieldName}(string value) { ... }
        public void Click{ButtonName}() { ... }
    }
}
```

### Rule 3: Validators

```csharp
namespace Project.POM.Validators
{
    public class {PageName}Validators : Validator<{PageName}Selectors>
    {
        public void Validate{PageName}Screen() { ... }
        public void Validate{ElementName}IsDisplayed() { ... }
    }
}
```

### Rule 4: Steps

```csharp
namespace Project.POM.Steps
{
    [Binding]
    public class {PageName}Steps
    {
        [When(@"I navigate to the (.*), {PageName} Screen.")]
        public void WhenINavigateTo{PageName}Screen(string tenant) { ... }
    }
}
```

### Rule 5: PagesInit Registration

```csharp
public static {PageName}Page {PageName}Page => GetPage<{PageName}Page>();
```

### Rule 6: Existence Check & Reuse Detection (CRITICAL — MANDATORY)

**Before generating ANY code file, the agent MUST scan the existing project files to prevent duplicates. This includes both exact matches AND semantically similar items that serve the same purpose.**

#### Step 0: Pre-Generation Scan (runs BEFORE any code generation)

```
MANDATORY SCAN — Execute this BEFORE generating ANY code:

1. READ all files in Steps/*.cs
   → Extract every [Given/When/Then(@"...")] regex pattern
   → Extract method bodies (to understand what each step DOES)
   → Build STEP_REGISTRY: { regex → file, method, bodyActions }

2. READ all files in Pages/*.cs
   → Extract every public method signature + parameters
   → Extract method bodies (to understand the action performed)
   → Build PAGE_METHOD_REGISTRY: { className → [{ name, params, bodyActions }] }

3. READ all files in Selectors/*.cs
   → Extract every property name, CSS selector value, and return type
   → Build SELECTOR_REGISTRY: { className → { propertyName → { cssSelector, returnType } } }

4. READ all files in Validators/*.cs
   → Extract every public method signature + parameters
   → Extract method bodies (to understand what is validated)
   → Build VALIDATOR_METHOD_REGISTRY: { className → [{ name, params, bodyActions }] }

5. READ PagesInit.cs
   → Extract every registered page
   → Build PAGESINIT_REGISTRY: [PageName, PageName, ...]
```

#### Similarity Detection (CRITICAL — goes beyond exact names)

The agent MUST apply **three-level matching** for every item it intends to generate:

##### Level 1: Exact Match
Name or regex pattern is identical to an existing item.
→ **SKIP** — this is an obvious duplicate.

##### Level 2: Semantic Similarity (name-based)
The candidate name is similar to an existing item. Apply these checks:

| Check | Example — Existing | Example — Candidate | Verdict |
|-------|-------------------|---------------------|---------|
| **Substring containment** | `ClickApproveButton()` | `ClickApprovePaymentButton()` | POTENTIAL DUPLICATE — same core action |
| **Same verb + same target** | `OpenPayment()` | `OpenPaymentDetails()` | POTENTIAL DUPLICATE — may do the same thing |
| **Parameterized covers specific** | `ValidatePaymentHasStatus(string status)` | `ValidatePaymentIsInputted()` | DUPLICATE — parameterized version already handles this |
| **Different verb, same target** | `GetPaymentStatus()` | `ReadPaymentStatus()` | POTENTIAL DUPLICATE — different name, same outcome |
| **Same CSS selector target** | `PaymentStatus` → `[id*='StatusLabel']` | `OutgoingPaymentStatus` → `[id*='StatusLabel']` | DUPLICATE — same HTML element |

**Name similarity heuristic:**
```
FOR candidate method/property to generate:
  1. TOKENIZE the name into words:
     "ClickApprovePaymentButton" → [Click, Approve, Payment, Button]
  
  2. FOR EACH existing method/property in the same class:
     TOKENIZE existing name → [Click, Approve, Button]
     
     COMPUTE overlap = (shared tokens) / (max tokens of either)
     
     IF overlap ≥ 0.60 → flag as POTENTIAL DUPLICATE, proceed to Level 3
     
  3. CHECK for parameterized generalization:
     IF existing method has a parameter that could accept the specific value
     implied by the candidate method name → flag as POTENTIAL DUPLICATE
     
     Example:
       Existing: FillField(string fieldName, string value)
       Candidate: FillPaymentDetails(string value)
       → POTENTIAL DUPLICATE if "PaymentDetails" is a valid fieldName value
```

##### Level 3: Behavioral Comparison (resolves Level 2 flags)

When Level 2 flags a potential duplicate, the agent MUST compare **what the code actually does**:

```
FOR EACH potential duplicate flagged by Level 2:

  1. READ the body/implementation of the existing method
  2. COMPARE the actions:
     - Does it interact with the same UI element(s) / selector(s)?
     - Does it perform the same type of action (click, fill, validate, navigate)?
     - Does it call the same underlying page/selector methods?
     - Would the existing method achieve the same outcome if called with
       appropriate parameters?
  
  3. DECIDE:
     CONFIRMED DUPLICATE  → SKIP generation, reuse existing, log reason
     FALSE POSITIVE        → PROCEED with generation, log why it's different
     UNCERTAIN             → Generate with [TODO: verify not duplicate of {existing}]
                             and flag for Stage 5 Review
```

**Selector-specific behavioral comparison:**
```
FOR EACH selector property to generate:
  1. COMPARE CSS selector VALUE (not just property name)
     - Same selector string → DUPLICATE regardless of property name
     - Overlapping selector (e.g., "[id*='Status']" vs "[id='PaymentStatusLabel']")
       → Flag as POTENTIAL DUPLICATE, check if they resolve to same element
  2. COMPARE return type
     - SingleElementSelector vs MultipleElementSelector targeting same locator
       → NOT a duplicate (different purpose)
```

#### Decision Matrix (per item to generate)

| What to Generate | Level 1 (Exact) | Level 2 (Similar) | Level 3 (Behavioral) | Action |
|-----------------|-----------------|-------------------|---------------------|--------|
| Step definition | Regex identical | Regex overlaps or captures same input | Method body does same actions | **SKIP** + log |
| Page method | Same name + signature | Overlapping name tokens ≥ 60% | Same selectors/actions in body | **SKIP** + log |
| Selector property | Same property name | Same/overlapping CSS selector value | Resolves to same HTML element | **SKIP** + log |
| Validator method | Same name + signature | Overlapping name tokens ≥ 60% | Same assertion logic | **SKIP** + log |
| PagesInit | Same page name | — | — | **SKIP** + log |

#### Logging

Every decision must be logged in the state output:

```json
{
  "reusedSteps": [
    {"step": "When I open the Outgoing dashboard", "existingFile": "Steps/CommonSteps.cs", "matchLevel": "exact", "reason": "Exact regex match"},
    {"step": "When I approve the Outgoing payment", "existingFile": "Steps/OutgoingSteps.cs", "matchLevel": "semantic", "reason": "Existing ClickApproveButton() in OutgoingPaymentDetailsPage covers this action"}
  ],
  "skippedGenerations": [
    {"type": "selector", "name": "OutgoingPaymentDetailsSelectors.PaymentStatusText", "matchLevel": "behavioral", "reason": "Existing selector 'PaymentStatus' uses same CSS [id*='StatusLabel'] — resolves to same element"},
    {"type": "page_method", "name": "OutgoingPaymentDetailsPage.ApprovePayment", "matchLevel": "semantic", "reason": "Existing ClickApproveButton() performs same action on same selector"},
    {"type": "validator", "name": "OutgoingDashboardValidator.ValidatePaymentIsInputted", "matchLevel": "semantic", "reason": "Existing ValidatePaymentHasStatus(string) covers this — call with 'INPUTTED'"},
    {"type": "pagesinit", "name": "OutgoingDashboardPage", "matchLevel": "exact", "reason": "Already registered in PagesInit.cs"}
  ],
  "uncertainDuplicates": [
    {"type": "page_method", "name": "OutgoingPaymentDetailsPage.FillValueDate", "similarTo": "OutgoingPaymentDetailsPage.FillDate", "reason": "70% token overlap but different target field — generated with TODO marker"}
  ]
}
```

**RULE: If the agent generates a duplicate step definition, page method, selector, or validator that already exists (at any match level), this is a CRITICAL failure that must be caught by Stage 5 Review.**

### Rule 7: TODO Placeholders

```csharp
// [TODO: verify selector from HTML]
// [TODO: Implement {action} logic after HTML inspection]
```

---

## Generation Algorithm

```
INPUT: stage4_output (feature files + analysis), stage4b_output (approved files)

═══════════════════════════════════════════════════════════════
STEP 0: MANDATORY EXISTENCE SCAN (MUST run first)
═══════════════════════════════════════════════════════════════

READ all existing project files to build registries:
  1. Steps/*.cs      → STEP_REGISTRY (all regex patterns)
  2. Pages/*.cs      → PAGE_METHOD_REGISTRY (all classes + methods)
  3. Selectors/*.cs  → SELECTOR_REGISTRY (all classes + properties)
  4. Validators/*.cs → VALIDATOR_METHOD_REGISTRY (all classes + methods)
  5. PagesInit.cs    → PAGESINIT_REGISTRY (all registered pages)
  6. Examples/StepDefinitions.md → KNOWN_PATTERNS (step catalog)

DO NOT proceed to Step 1 until all registries are built.

═══════════════════════════════════════════════════════════════
STEP 1: PARSE APPROVED FEATURE FILES
═══════════════════════════════════════════════════════════════

FOR EACH approved feature file in stage4b_output.reviewedFeatureFiles:
  1. Parse all Gherkin steps
  2. Identify #[NEW STEP] markers — these need new step definitions
  3. Identify #[ADDED] markers — these reuse existing step definitions
  4. Catalog all pages/screens referenced

═══════════════════════════════════════════════════════════════
STEP 2: REUSE CHECK (three-level matching against registries)
═══════════════════════════════════════════════════════════════

FOR EACH step in feature files:
  Level 1: CHECK STEP_REGISTRY for exact regex match → reuse
  Level 2: CHECK STEP_REGISTRY for overlapping regex patterns → flag
  Level 3: IF flagged, compare method bodies → confirm or dismiss
  Log every decision to reusedSteps or skippedGenerations

FOR EACH identified page method:
  Level 1: CHECK PAGE_METHOD_REGISTRY for exact method name → skip
  Level 2: Tokenize candidate name, compare to existing methods (≥60% overlap) → flag
  Level 3: IF flagged, compare action performed (selectors used, outcome) → confirm or dismiss
  IF uncertain: generate with [TODO: verify not duplicate of {existing}]

FOR EACH identified selector:
  Level 1: CHECK SELECTOR_REGISTRY for exact property name → skip
  Level 2: CHECK SELECTOR_REGISTRY for same/overlapping CSS selector value → flag
  Level 3: IF flagged, determine if they resolve to same HTML element → confirm or dismiss

FOR EACH identified validator:
  Level 1: CHECK VALIDATOR_METHOD_REGISTRY for exact method name → skip
  Level 2: Tokenize candidate name, compare (≥60% overlap) → flag
  Level 2b: CHECK for parameterized generalization covering specific case → flag
  Level 3: IF flagged, compare assertion logic → confirm or dismiss

FOR PagesInit registration:
  CHECK PAGESINIT_REGISTRY → skip if already registered

═══════════════════════════════════════════════════════════════
STEP 3: GENERATE STEP DEFINITIONS
═══════════════════════════════════════════════════════════════

FOR EACH #[NEW STEP]:
  1. Create step definition method with proper regex
  2. Add to appropriate Steps file (existing or new)
  3. Follow naming conventions from FrameworkConventions

═══════════════════════════════════════════════════════════════
STEP 4: GENERATE PAGE OBJECTS
═══════════════════════════════════════════════════════════════

FOR EACH identified page in stage4_output.identifiedPages:
  IF page exists:
    Add new methods only
  ELSE:
    Generate full Page + Selectors + Validators triple
    Register in PagesInit.cs

═══════════════════════════════════════════════════════════════
STEP 5: GENERATE SELECTORS
═══════════════════════════════════════════════════════════════

FOR EACH identified selector in stage4_output.identifiedSelectors:
  IF HTML files available:
    Extract IDs and generate CSS selectors
  ELSE:
    Generate TODO placeholders for selectors

═══════════════════════════════════════════════════════════════
STEP 6: UPDATE PAGESINIT
═══════════════════════════════════════════════════════════════

FOR EACH new page generated:
  Add registration line to PagesInit.cs
```

---

## Reference Files

| File | Purpose | When to Reference |
|------|---------|-------------------|
| [Examples/StepDefinitions.md](Examples/StepDefinitions.md) | Step definition regex patterns from existing .cs files | To find reusable steps (CRITICAL) |
| [Examples/FeaturePatterns.md](Examples/FeaturePatterns.md) | Feature structure, step categories | For understanding step patterns |
| [Skills/FrameworkConventions.md](Skills/FrameworkConventions.md) | POM framework code patterns | For correct C# code structure |

---

## Handoff

When code generation is complete, the Orchestrator:
1. Validates all `#[NEW STEP]` markers have corresponding step definition implementations
2. Validates new pages are registered in PagesInit.cs
3. Passes full state (including stage4c_output) to Review/Critic Agent (Stage 5)
