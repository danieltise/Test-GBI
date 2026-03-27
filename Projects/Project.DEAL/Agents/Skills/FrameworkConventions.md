# Skill: Framework Conventions

## Overview

Shared skill containing all DEAL automation framework conventions, patterns, and standards. Used by the Automation Generation Agent and Review/Critic Agent to ensure generated code integrates seamlessly with the existing codebase.

---

## 1. Technology Stack

| Aspect | Technology |
|--------|------------|
| Language | C# (.NET Framework) |
| Test Framework | SpecFlow (BDD/Gherkin) |
| Assertion Library | NUnit |
| Browser Automation | Selenium WebDriver |
| Design Pattern | Page Object Model (POM) with Validators |
| Paradigm | Object-Oriented Programming (OOP) |

---

## 2. Layered Architecture

```
Feature File (.feature) → Steps (Steps/*.cs) → Pages (Pages/*.cs) + Validators (Validators/*.cs) → Selectors (Selectors/*.cs) → Garanti.Automation Framework
```

| Layer | Responsibility |
|-------|---------------|
| Feature Files | Gherkin scenarios with steps |
| Steps | [Binding] classes mapping Gherkin to Page method calls |
| Pages | User action methods (Page<S,V> inheritance) |
| Validators | Assertion methods (Validator<S> inheritance) |
| Selectors | UI element locators (SingleElementSelector, MultipleElementSelector) |
| PagesInit | Static page factory, dependency injection |

---

## 3. Class Patterns

### Page Class

```csharp
using Project.Deal.Selectors;
using Project.Deal.Validators;

namespace Project.Deal.Pages
{
    public class {PageName}Page : Page<{PageName}Selectors, {PageName}Validators>
    {
        // Navigation
        public void NavigateTo{Section}()
        {
            this.Map.{Element}.Wait.IsClickable();
            this.Map.{Element}.Click();
        }

        // Input
        public void Fill{FieldName}(string value)
        {
            this.Map.{FieldName}Field.Wait.IsEnabled();
            this.Map.{FieldName}Field.Clear();
            this.Map.{FieldName}Field.SendKeys(value);
        }

        // Click
        public void Click{ButtonName}()
        {
            this.Map.{ButtonName}Button.Wait.IsClickable();
            this.Map.{ButtonName}Button.Click();
        }

        // Select dropdown
        public void Select{FieldName}(string option)
        {
            this.Map.{FieldName}Dropdown.Click();
            this.Map.{FieldName}DropdownOptions.Wait.IsVisible();
            this.Map.{FieldName}DropdownOptions.Click(element => element.Text == option);
        }

        // Read value
        public string Get{FieldName}()
        {
            this.Map.{FieldName}.Wait.IsVisible();
            return this.Map.{FieldName}.Text;
        }

        // Wait for loading
        public void WaitForLoading()
        {
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }
    }
}
```

### Validator Class

```csharp
using Project.Deal.Selectors;
using NUnit.Framework;

namespace Project.Deal.Validators
{
    public class {PageName}Validators : Validator<{PageName}Selectors>
    {
        public void Validate{PageName}Screen()
        {
            Assert.IsTrue(this.Map.{MainElement}.Wait.IsVisible(),
                "{PageName} screen is not displayed.");
        }

        public void Validate{ElementName}IsDisplayed()
        {
            Assert.IsTrue(this.Map.{ElementName}.Wait.IsVisible(),
                "{ElementName} is not displayed.");
        }

        public void Validate{ElementName}Text(string expectedText)
        {
            this.Map.{ElementName}.Wait.IsVisible();
            Assert.AreEqual(expectedText, this.Map.{ElementName}.Text,
                $"Expected text '{expectedText}' but found '{this.Map.{ElementName}.Text}'");
        }

        public void Validate{PageName}FeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            Assert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage),
                $"Expected feedback '{feedbackMessage}' not found.");
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
        }
    }
}
```

### Selector Class

```csharp
using Garanti.Automation.Outsystems;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class {PageName}Selectors
    {
        public SingleElementSelector {ElementName}
        {
            get { return new SingleElementSelector(By.CssSelector("[id*={IdPart}]")); }
        }

        public MultipleElementSelector<SingleElementSelector> {ElementName}List
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id={ContainerId}] > table > tbody > tr > td:nth-child({n}) > span")); }
        }

        public DropDownSelectors {ElementName}DropdownOption
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }
    }
}
```

### Steps Class

```csharp
using TechTalk.SpecFlow;
using NUnit.Framework;

namespace Project.Deal.Steps
{
    [Binding]
    public class {PageName}Steps
    {
        [When(@"I navigate to the (.*), {PageName} Screen.")]
        public void WhenINavigateTo{PageName}Screen(string tenant)
        {
            PagesInit.CustomerMenusPage.ClickMenuOption("{PageName}");
            PagesInit.{PageName}Page.Validate().Validate{PageName}Screen();
        }

        [When(@"I {action} on (.*).")]
        public void WhenI{Action}On(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
                PagesInit.{PageName}Page.{Action}DE();
            else if (tenant == Constants.NL_TENANT)
                PagesInit.{PageName}Page.{Action}NL();
        }
    }
}
```

### PagesInit Registration

```csharp
public static {PageName}Page {PageName}Page => GetPage<{PageName}Page>();
```

---

## 4. Naming Conventions

### Selector Naming

| UI Element | Selector Name Pattern |
|------------|----------------------|
| Button | {Action}Button (SaveButton, UploadButton) |
| Input field | {FieldName}Field or {FieldName} |
| Dropdown | {FieldName}Dropdown |
| Dropdown search | {FieldName}DropdownSearchField |
| Dropdown options | {FieldName}DropdownOption |
| Table | {Name}Table |
| Table column list | {TableName}{ColumnName}ColumnList |
| Tab | {Name}Tab |
| Link | {Action}Link |
| Label/Text | {Name}Label or {Name}Text |

### Page Method Naming

| Action | Method Pattern |
|--------|---------------|
| Navigate | NavigateTo{Target}() |
| Fill input | Fill{FieldName}(string value) |
| Click | Click{ElementName}() |
| Select dropdown | Select{FieldName}(string option) |
| Read value | Get{FieldName}() |
| Check state | Is{ElementName}Displayed() |

### Validator Method Naming

| Validation | Method Pattern |
|-----------|---------------|
| Screen visible | Validate{PageName}Screen() |
| Element visible | Validate{ElementName}IsDisplayed() |
| Text equals | Validate{ElementName}Text(string expected) |
| Element enabled | Validate{ElementName}IsEnabled() |
| Feedback | Validate{PageName}FeedbackMessage(string msg) |

### Step Definition Patterns

| Gherkin Pattern | Regex | C# Parameter |
|-----------------|-------|--------------|
| `<tenant>` | `(.*)` | `string tenant` |
| `<user>` | `(.*)` | `string user` |
| `'OPEN'` | `'(.*)'` | `string status` |
| Data table | - | `Table table` |

---

## 5. Selector Strategy Priority

1. `[id*='{uniqueIdPart}']` — Partial ID match (PREFERRED)
2. `[id$='{idSuffix}']` — ID suffix match
3. `[id='{exactId}']` — Exact ID match
4. `[id={containerId}] > {child}` — ID-based parent with child
5. `[data-{attr}='{value}']` — Data attribute (when no ID)
6. `[role=tab][data-tab='{n}']` — Role + data combination
7. `.{class-name}` — Class-based (last resort)

**Never use XPath selectors.**

---

## 6. Step Vocabulary Standards

### Correct Vocabulary (USE)

| Action | Correct Phrasing |
|--------|-----------------|
| Open tab and read | "When I open the {Tab} tab and read the {CustomerType} Customer information on <tenant>." |
| Edit all fields | "When I edit all the fields and save the {Tab} tab on <tenant>." |
| Edit mandatory | "When I edit the mandatory fields and save the {Tab} tab on <tenant>." |
| Navigate to screen | "When I navigate to the <tenant>, {Screen} Screen." |
| Login | "When the user logs in as <user>." |
| Logout | "When I logout from DEAL application." |
| Authorize | "Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>." |

### Incorrect Vocabulary (NEVER USE)

| Wrong | Correct |
|-------|---------|
| "view", "access" | "open...and read" |
| "modify", "update and submit" | "edit...and save" |
| "go to", "open page" | "navigate to...Screen" |
| "log out", "sign out" | "logout from DEAL application" |

---

## 7. Customer Type Naming

| Account Type | Main Customer | Secondary Customer |
|-------------|---------------|-------------------|
| Single | Main Single Customer | — |
| Conjoint | Main Conjoint Customer | Conjoint Customer |
| Empowered-Child (1 parent) | Main Empowered-Child Customer | Empowered One Customer |
| Empowered-Child (2 parents) | Main Empowered-Child II Customer | Empowered One II Customer, Empowered Two Customer |
| Single with POA | Main Single Customer | Main Power of Attorney Customer |
| Empowered | Main Empowered Customer | — |
| Power of Attorney | Main Power of Attorney Customer | — |

---

## 8. OOP Principles Applied

| Principle | Application |
|-----------|------------|
| **Inheritance** | Page inherits Page<M,V>, Validator inherits Validator<M> |
| **Encapsulation** | Selectors as properties, Page methods encapsulate action sequences |
| **Composition** | Page composes Selectors and Validators |
| **Single Responsibility** | Selectors=locators, Pages=actions, Validators=assertions, Steps=bindings |
| **DRY** | CommonPageActions, Constants for shared values |

---

## 9. File Organization

```
Projects/Project.Deal/
├── Features/        # Final feature files (NEVER write directly here from agents)
├── Steps/           # Step definition [Binding] classes
├── Pages/           # Page action classes
├── Selectors/       # UI element locator classes
├── Validators/      # Assertion classes
├── Data/            # Test data files
├── Models/          # Data model classes
├── Constants.cs     # Shared constants
├── PagesInit.cs     # Page factory registrations
├── Settings.cs      # Test settings
└── TestBase.cs      # Base test configuration
```

---

## 10. Constants

```csharp
// Tenant constants
Constants.DE_TENANT    // "Germany"
Constants.NL_TENANT    // "Netherlands"

// User constants
Constants.TST_INPUTTER_USER
Constants.TST_AUTH_USER

// Status constants
"INITIAL SCREENING", "OPEN", "DUPLICATE HIT", "TO BE AUTHORIZED", "AUTHORIZED", "REJECTED"

// Screen names
"On Boarding", "Account Maintenance", "Client Risk Profiling", "Documents", "Dashboard", "Registration", "Customers"

// Tab names
"Personal Data", "Address / Contact Data", "Identification & Verification", "Tax Information"
```

---

## Used By

| Agent | Purpose |
|-------|---------|
| [4_AutomationGenerationAgent](../4_AutomationGenerationAgent.md) | Generate code following all conventions |
| [5_ReviewCriticAgent](../5_ReviewCriticAgent.md) | Validate code against all conventions |
| [Review_FrameworkCompliance](../Subagents/Review_FrameworkCompliance.md) | Detailed compliance checking |
