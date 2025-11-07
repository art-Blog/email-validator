<!--
Sync Impact Report
Version change: 1.0.0 -> 1.1.0
Modified principles:
- Added VI. zh-TW Documentation Standard
Added sections:
- None
Removed sections:
- None
Templates requiring updates:
- ✅ .specify/templates/plan-template.md
- ✅ .specify/templates/spec-template.md
- ✅ .specify/templates/tasks-template.md
- ⚠ .specify/templates/commands (directory absent; no command templates to update)
Follow-up TODOs:
- None
-->

# Email Validator Constitution

## Core Principles

### I. Test-Driven Delivery Mandate
Tests drive every code change: define failing unit/integration tests before implementation, run
them via automated pipelines, and keep the Red -> Green -> Refactor cadence visible in reviews.
- Rules: all feature branches include new failing tests, builds block on missing or skipped tests,
  and regression suites must cover every service entry point.
- Rationale: enforcing TDD guarantees correctness in a validation-heavy product and documents
  expected behavior better than ad-hoc notes.

### II. KISS-First Simplicity
Prefer the smallest viable approach for every feature, minimizing abstractions, dependencies, and
configuration until complexity is justified by a measurable need.
- Rules: no speculative interfaces, stick to console-friendly I/O contracts, and document any
  deviation from the simplest design as part of the plan review.
- Rationale: a lightweight email validator thrives on clarity; simple code keeps onboarding and
  audits fast.

### III. SOLID-Centered Design Contracts
All production code honors SOLID: single-purpose classes, explicit interfaces, and dependency
inversion around abstractions to keep validation logic testable and extendable.
- Rules: services expose interfaces, implementations stay stateless where possible, and new
  dependencies are injected rather than instantiated inline.
- Rationale: SOLID boundaries enable feature flags, mockable services, and future protocol support
  without rewrites.

### IV. ASP.NET Core 10 Console Baseline
The application runs as an ASP.NET Core 10.0 console host (generic host) targeting the latest LTS
SDK, using built-in dependency injection, configuration, and logging primitives.
- Rules: no alternate frameworks, CLI tooling must bootstrap via `Host.CreateApplicationBuilder`,
  and cross-platform console behavior is validated on Linux.
- Rationale: locking the runtime keeps operational scripts predictable and compatible with modern
  .NET tooling.

### V. Service-Wrapped Operations
Shared operations (validation, formatting, transport) live inside dedicated services that encapsulate
side effects and reusable logic for CLI commands or future hosts.
- Rules: any reusable action must ship with a service + interface pair, consumers depend on the
  abstraction, and services expose synchronous + async methods when latency-sensitive.
- Rationale: service wrappers isolate complexity, simplify mocking for TDD, and allow future reuse
  by other front-ends.

### VI. zh-TW Documentation Standard
All human-facing documents (PRDs, specs, plans, tasks, README, release notes) must be authored in
Traditional Chinese (zh-TW) to ensure consistent communication across teams.
- Rules: narrative text, acceptance criteria, and checklist items use zh-TW; English terms remain only
  for code identifiers or when quoting canonical API names.
- Rationale: a unified language standard shortens review cycles and keeps stakeholder alignment
  without ad-hoc translation.

## Technology Stack Standards

- Language & Runtime: C# targeting .NET 10 SDK with ASP.NET Core 10 console host templates.
- Tooling: `dotnet test` is the authoritative test runner; xUnit is preferred for unit coverage.
- Observability: rely on `ILogger<T>` and structured logging; no custom logging frameworks.
- Packaging: distribute via `dotnet publish` single-file console artifacts unless deployment demands
  otherwise.

## Delivery Workflow & Quality Gates

1. Author spec/plan updates that explicitly call out how TDD, KISS, SOLID, ASP.NET Core baseline,
   and service reuse will be satisfied.
2. Create tests first, demonstrate failing state, then implement features until tests pass; reviewers
   reject PRs lacking this evidence.
3. Keep console UX simple: arguments/STDIN in, STDOUT/STDERR out, with services handling business
   logic.
4. Document service boundaries and dependency graphs in specs to maintain SOLID compliance.
5. Validate every project artifact for zh-TW coverage before review; documents in other languages
   must be localized prior to approval.

## Governance

- This constitution overrides conflicting documents; deviations require an exception memo approved
  by maintainers and recorded in specs.
- Amendments demand a rationale, impact analysis on templates, and semantic version bump.
- Compliance reviews occur at planning (Constitution Check), before merging (code review checklist),
  and quarterly via architecture audits targeting TDD evidence, SOLID interfaces, and service reuse.
- Versioning: MAJOR for altered principles/governance, MINOR for new principles/sections, PATCH for
  clarifications.

**Version**: 1.1.0 | **Ratified**: 2025-11-07 | **Last Amended**: 2025-11-07
