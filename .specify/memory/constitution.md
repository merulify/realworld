<!--
Sync Impact Report
Version change: template -> 1.0.0
Modified principles:
- Unspecified template principle 1 -> I. Backend Unit Tests Are Mandatory
- Unspecified template principle 2 -> II. Frontend Behavior Must Be Unit Tested
- Unspecified template principle 3 -> III. Authentication And Authorization Are Required Design Inputs
- Unspecified template principle 4 -> IV. Spec-Driven Incremental Delivery
- Unspecified template principle 5 -> V. Validation Gates Before Merge
Added sections:
- Implementation Standards
- Delivery Workflow
Removed sections:
- None
Templates requiring updates:
- ✅ .specify/templates/plan-template.md
- ✅ .specify/templates/spec-template.md
- ✅ .specify/templates/tasks-template.md
- ✅ .github/copilot-instructions.md
Follow-up TODOs:
- None
-->
# Conduit Constitution

## Core Principles

### I. Backend Unit Tests Are Mandatory
Every backend feature change that alters handlers, validators, domain rules, data
mapping, or authorization behavior MUST include or update unit tests in
`backend/tests/Conduit.UnitTests/`. Test files MUST mirror the feature structure
under `backend/src/Conduit/Features/`, and validators and handlers MUST be
covered for happy paths, invalid inputs, and permission-sensitive behavior.
Rationale: Conduit's backend rules are concentrated in MediatR handlers and
validators; regressions are cheapest to catch there.

### II. Frontend Behavior Must Be Unit Tested
Every frontend change to components or services MUST ship with co-located
`*.spec.ts` coverage for the behavior being added or changed. Component tests
MUST verify rendered states and user-triggered behavior; service tests MUST
verify request orchestration, state transitions, and error handling. Rationale:
the Angular client expresses product behavior directly in components and shared
services, so the change is incomplete until that behavior is executable in tests.

### III. Authentication And Authorization Are Required Design Inputs
Every feature specification, plan, task list, and implementation review MUST
explicitly state the authentication model, the authorization rules, and the
guest-versus-authenticated behavior for the affected flows. When no protection is
required, the artifact MUST say so explicitly. Ownership checks, follow/favorite
permissions, and profile visibility rules MUST be treated as acceptance criteria,
not incidental implementation details. Rationale: Conduit exposes public content
while restricting mutations and user-specific feeds, so omitted auth analysis is a
product defect.

### IV. Spec-Driven Incremental Delivery
Work MUST remain organized as independently testable user stories with explicit
acceptance scenarios, measurable outcomes, and a documented MVP slice. Plans and
tasks MUST preserve traceability from user story to implementation and validation.
Rationale: the repository uses Speckit artifacts to control scope and keep work
reviewable in small, demonstrable increments.

### V. Validation Gates Before Merge
Before merge, affected backend work MUST pass backend unit tests and a backend
build, and affected frontend work MUST pass frontend unit tests and a frontend
build. E2E runs are not required for validation in this repository. If a change
touches both stacks, both sets of gates MUST pass. Rationale: this repo's fastest
reliable safety checks are the focused unit suites and stack-specific builds.

## Implementation Standards

- Backend changes MUST follow the existing .NET, xUnit, FluentAssertions, Moq,
  and EF InMemory testing patterns already used in `backend/tests/Conduit.UnitTests/`.
- Frontend tests MUST stay co-located with the source file they verify and use the
  repository's Vitest-based test setup.
- New specifications MUST describe empty states, validation errors, and
  permission failures whenever a feature exposes user-visible flows.
- Data model or API changes MUST document whether existing JWT-based auth,
  ownership rules, or public-read behavior are preserved or modified.

## Delivery Workflow

1. Specifications MUST define prioritized user stories, acceptance scenarios,
   auth/authz behavior, and testable success criteria before implementation.
2. Plans MUST fail the constitution check unless required tests, auth/authz
   analysis, and validation commands are identified.
3. Tasks MUST include the concrete test work needed for each affected backend
   or frontend slice; test tasks are not optional when behavior changes.
4. Reviews MUST verify constitution compliance explicitly, including whether the
   final change added the required tests and ran the expected validation gates.

## Governance

This constitution supersedes conflicting local workflow habits for the Conduit
repository. Amendments require a documented update to this file, a sync review of
dependent templates and guidance documents, and a clear semantic-versioning
decision recorded in the Sync Impact Report. Versioning follows semantic rules:
MAJOR for incompatible governance changes or principle removal, MINOR for new
principles or materially expanded obligations, and PATCH for wording-only
clarifications. Compliance review is mandatory for every specification, plan,
task list, and implementation review. Runtime guidance in `.github/copilot-instructions.md`
MUST remain consistent with this constitution.

**Version**: 1.0.0 | **Ratified**: 2026-06-04 | **Last Amended**: 2026-06-04
