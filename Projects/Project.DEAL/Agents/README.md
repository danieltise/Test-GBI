# Test Generation Pipeline — Architecture Guide

## Overview

This is a sequential pipeline architecture for generating test cases and automation code from requirements documents. It replaces the previous parallel-agent approach with a controlled, staged pipeline.

---

## Architecture

```
┌──────────────────────────────────────────────────────────────────────┐
│                         ORCHESTRATOR                                  │
│                   (Controls flow and state)                           │
└──────────────────────────────────────────────────────────────────────┘
    │
    ├─▶ Stage 1: Requirements Agent        → Parse requirements
    ├─▶ Stage 2: Test Design Agent         → Generate test cases
    │       ├─ Subagent: Gap Analysis
    │       └─ Subagent: Scenario Decomposition
    ├─▶ Stage 3: HUMAN EXTRACTION GATE     → User extracts for Zephyr
    ├─▶ Stage 4: Automation Generation     → .feature + C# code
    ├─▶ Stage 5: Review / Critic Agent     → Quality gate
    │       ├─ Subagent: Coverage Check
    │       └─ Subagent: Framework Compliance
    └─▶ Stage 6: Export Agent              → Format deliverables
```

---

## File Structure

```
Agents/
│
├── Orchestrator.md                          # Pipeline controller
├── 1_RequirementsAgent.md                   # Stage 1: Parse requirements
├── 2_TestDesignAgent.md                     # Stage 2: Generate test cases
├── 3_HumanExtractionGate.md                 # Stage 3: User review + Zephyr
├── 4_AutomationGenerationAgent.md           # Stage 4: Feature + code gen
├── 5_ReviewCriticAgent.md                   # Stage 5: Quality gate
├── 6_ExportAgent.md                         # Stage 6: Format outputs
│
├── Skills/                                  # Shared capabilities
│   ├── Parsing.md                           # Document parsing
│   ├── Formatting.md                        # Output formatting
│   ├── RiskExpansion.md                     # Risk-based test expansion
│   └── FrameworkConventions.md              # DEAL framework patterns
│
├── Subagents/                               # Controlled depth (only Test Design + Review)
│   ├── TestDesign_GapAnalysis.md            # Coverage gap analysis
│   ├── TestDesign_ScenarioDecomposition.md  # Complex scenario breakdown
│   ├── Review_CoverageCheck.md              # Requirement traceability check
│   └── Review_FrameworkCompliance.md        # Code convention check
│
├── Examples/                                # Reference patterns (preserved)
│   ├── AccountTypes.md                      # Tenant-specific account configs
│   ├── AgentWorkflow.md                     # End-to-end walkthrough examples
│   ├── FeaturePatterns.md                   # Feature file structure patterns
│   └── StepDefinitions.md                   # Step definition regex catalog
│
└── SpecFlowGenerator/                       # [LEGACY] Previous parallel agents
    ├── README_AgentSelection.md
    ├── GenerateTestCasesFromRequirements.md
    ├── GenerateTestCasesFromRequirementsAndFeatures.md
    ├── GenerateFeatureFiles.md
    ├── GenerateStepImplementationCode.md
    ├── GenerateUpdatedTestScenarios.md
    ├── Examples_AccountTypes.md
    ├── Examples_AgentWorkflow.md
    ├── Examples_FeaturePatterns.md
    └── Examples_StepDefinitions.md
```

---

## Migration Map (Old → New)

| Old (Parallel Agents) | New (Pipeline) | What Happened |
|---|---|---|
| GenerateTestCasesFromRequirements.md | **1_RequirementsAgent** (parsing) + **2_TestDesignAgent** (generation) | Split: parsing separated from generation |
| GenerateTestCasesFromRequirementsAndFeatures.md | **Subagents/TestDesign_GapAnalysis** | Absorbed into Test Design as subagent |
| GenerateFeatureFiles.md | **4_AutomationGenerationAgent** (create mode) | Moved to single automation agent |
| GenerateStepImplementationCode.md | **4_AutomationGenerationAgent** (code gen) | Moved to single automation agent |
| GenerateUpdatedTestScenarios.md | **4_AutomationGenerationAgent** (update mode) | Moved to single automation agent |
| Test_Case_Generation_Rules.md | **Skills/Parsing** + **Skills/RiskExpansion** | Split into reusable skills |
| Examples_*.md | **Examples/** (preserved as-is) | Moved to Examples/ subfolder |
| README_AgentSelection.md | **Orchestrator** (routing logic) | Absorbed into Orchestrator |

---

## Key Design Decisions

### 1. Sequential, Not Parallel
Each stage completes before the next begins. This eliminates coordination complexity.

### 2. Subagents Only Where Needed
Only Test Design (Stage 2) and Review (Stage 5) have subagents. This gives depth without chaos.

### 3. Human Extraction Gate
Pipeline pauses after test case generation so you can extract test cases for Zephyr/Jira before automation begins.

### 4. Skills Are Shared
Parsing, Formatting, Risk Expansion, and Framework Conventions are shared across agents — no duplicated logic.

### 5. Targeted Failure Routing
Review failures route back to the specific failing stage, not a full pipeline restart.

### 6. Single Source of Truth
The Orchestrator maintains one state object passed between all stages.

---

## Quick Start

### Run Full Pipeline
```
"Run the test generation pipeline for [requirements document]"
```

### Resume After Human Gate
```
"Continue pipeline - test cases approved"
```

### Run Gap Analysis Only
```
"Run the test generation pipeline for [requirements] with existing features [paths] in gap_analysis mode"
```

### Export for Zephyr Only
```
"Export test cases as CSV for Zephyr import"
```

---

## Output Locations

| What | Where |
|------|-------|
| Test Case Pack | `Intermediary Testcases/{name}_TestCases.md` |
| Feature Files | `IntermediaryFeatures/{name}.feature` |
| Generated Code | `Projects/Project.Deal/{Layer}/` |
| Zephyr CSV | `Intermediary Testcases/{name}_Zephyr.csv` |
| Pipeline Summary | Displayed in chat |
