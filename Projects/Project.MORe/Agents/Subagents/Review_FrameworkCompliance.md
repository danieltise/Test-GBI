# Subagent: Review — Framework Compliance

## Overview

Subagent of the **Review/Critic Agent** (Stage 5). Checks generated code and feature files against MORe framework conventions, SpecFlow best practices, and the established OOP patterns.

**Parent Agent:** [5_ReviewCriticAgent.md](../5_ReviewCriticAgent.md)

---

## Purpose

- Validate feature file syntax and structure
- Check C# code follows Page Object Model conventions
- Verify step vocabulary consistency with existing codebase
- Confirm naming conventions followed
- Ensure selector strategy uses ID-based priority

---

## Input

| Input | Source |
|-------|--------|
| Feature files | `stage4_output.featureFiles` |
| Code files | `stage4_output.codeFiles` |
| Step markers | `stage4_output.newStepMarkers` |

---

## Output

```json
{
  "complianceResult": {
    "score": 0.92,
    "threshold": 0.90,
    "passed": true
  },
  "issues": [
    {
      "type": "syntax | naming | structure | vocabulary | selector | marker | pom_violation",
      "description": "string",
      "affectedFile": "string",
      "affectedLine": 0,
      "expectedPattern": "string",
      "actualPattern": "string",
      "severity": "critical | major | minor"
    }
  ]
}
```

---

## Checks Performed

### Feature File Checks

| Check | Expected | Severity |
|-------|----------|----------|
| Valid Gherkin syntax | Parseable by SpecFlow | Critical |
| Proper indentation | Tabs for steps, consistent spacing | Minor |
| @More_XX tag present | Sequential, unique | Major |
| @Automated tag present | On every scenario | Major |
| Examples table valid | Correct columns, proper tenant data | Major |
| Step markers present | #[NEW STEP] or #[ADDED] on all new steps | Major |
| Section comments present | For multi-customer scenarios | Minor |
| No hardcoded test data | Uses Examples parameters | Major |

### Code Checks

| Check | Expected | Severity |
|-------|----------|----------|
| Inherits from Page<S,V> | Pages: `Page<{Name}Selectors, {Name}Validators>` | Critical |
| Inherits from Validator<S> | Validators: `Validator<{Name}Selectors>` | Critical |
| PagesInit registration | `GetPage<{Name}Page>()` for new pages | Major |
| Correct namespaces | `Project.MORe.{Layer}` | Major |
| [Binding] attribute | On all Steps classes | Critical |
| Regex patterns in attributes | `[When(@"...")]`, `[Then(@"...")]`, `[Given(@"...")]` | Critical |
| PascalCase methods | All public methods | Minor |
| Selector naming | {ElementName}Button, {Name}Field, {Name}Dropdown | Minor |

### Vocabulary Checks

| Check | Expected | Severity |
|-------|----------|----------|
| "open...tab and read" | Not "view", "access", "look at" | Major |
| "edit...and save" | Not "modify", "update and submit" | Major |
| "navigate to...Screen" | Not "go to", "open page" | Major |
| "I logout from MORe application" | Exact match | Minor |
| Customer type naming | Matches [Examples/StepDefinitions.md](../Examples/StepDefinitions.md) conventions | Major |

### Selector Strategy Checks

| Check | Expected | Severity |
|-------|----------|----------|
| ID-based selectors preferred | `[id*=...]` or `[id$=...]` when HTML has IDs | Major |
| No XPath selectors | CSS selectors only | Major |
| Consistent naming | Follows naming table in FrameworkConventions skill | Minor |

---

## Reference Files

| File | Used For |
|------|----------|
| [FrameworkConventions](../Skills/FrameworkConventions.md) | All convention checks |
| [Examples/StepDefinitions.md](../Examples/StepDefinitions.md) | Vocabulary verification |
| [Examples/FeaturePatterns.md](../Examples/FeaturePatterns.md) | Feature structure verification |
