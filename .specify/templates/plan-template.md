# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command (or an equivalent planning flow)
and must remain synchronized with the Email Validator constitution.

> **語言要求**：除非為程式識別字或官方名詞，整份計畫必須以繁體中文 (zh-TW) 撰寫。

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# 13 / ASP.NET Core 10.0 console host (generic host)  
**Primary Dependencies**: .NET dependency injection, configuration, logging (`ILogger<T>`), xUnit  
**Storage**: [if applicable, e.g., files, in-memory cache, PostgreSQL or N/A]  
**Testing**: `dotnet test` (xUnit preferred) executed before and after implementation per TDD  
**Target Platform**: Cross-platform console (Linux verification required)  
**Project Type**: Single console project with services + CLI entrypoint  
**Performance Goals**: [domain-specific, e.g., <200ms validation per email or NEEDS CLARIFICATION]  
**Constraints**: Honor KISS, SOLID, and reusable service abstractions; list additional constraints here  
**Scale/Scope**: [domain-specific, e.g., batch size, throughput, concurrency or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **TDD Evidence**: Identify the failing tests that will be authored first (unit + integration) and
  how they prove feature correctness.
- **KISS Alignment**: Explain how the solution remains the simplest viable approach and list any
  complexity that needs explicit approval.
- **SOLID Interfaces**: Document the services/interfaces touched or added and how dependencies are
  injected.
- **ASP.NET Core 10 Console Baseline**: Confirm the feature remains inside the console host and uses
  built-in DI/config/logging primitives only.
- **Service Wrappers**: List the shared operation services affected/introduced and how other callers
  reuse them rather than duplicating logic.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
├── contract/
├── integration/
└── unit/

# [REMOVE IF UNUSED] Option 2: Web application (when "frontend" + "backend" detected)
backend/
├── src/
│   ├── models/
│   ├── services/
│   └── api/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
