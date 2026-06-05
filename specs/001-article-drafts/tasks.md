---

description: "Task list for implementing article drafts"
---

# Tasks: Article Drafts

**Input**: Design documents from `/specs/001-article-drafts/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/, quickstart.md

**Tests**: Backend unit tests and frontend unit tests are REQUIRED for all affected draft, authorization, editor, navigation, and list behavior.

**Organization**: Tasks are grouped by user story so each story can be implemented and validated independently.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Every task includes explicit file paths

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the implementation file surfaces needed for the feature across backend and frontend.

- [X] T001 Create draft handler file scaffolding in `backend/src/Conduit/Features/Articles/DraftCreate.cs`, `backend/src/Conduit/Features/Articles/DraftEdit.cs`, `backend/src/Conduit/Features/Articles/DraftList.cs`, `backend/src/Conduit/Features/Articles/DraftDetails.cs`, and `backend/src/Conduit/Features/Articles/DraftPublish.cs`
- [X] T002 [P] Create draft page scaffolding in `frontend/src/app/features/article/pages/drafts/drafts.component.ts`, `frontend/src/app/features/article/pages/drafts/drafts.component.html`, and `frontend/src/app/features/article/pages/drafts/drafts.component.spec.ts`
- [X] T003 [P] Create shared draft test scaffolding in `frontend/src/app/core/layout/header.component.spec.ts`, `frontend/src/app/features/article/pages/editor/editor.component.spec.ts`, `frontend/src/app/features/article/components/article-list.component.spec.ts`, `backend/tests/Conduit.UnitTests/Features/Articles/DraftCreateHandlerTests.cs`, `backend/tests/Conduit.UnitTests/Features/Articles/DraftEditHandlerTests.cs`, `backend/tests/Conduit.UnitTests/Features/Articles/DraftListHandlerTests.cs`, `backend/tests/Conduit.UnitTests/Features/Articles/DraftDetailsHandlerTests.cs`, and `backend/tests/Conduit.UnitTests/Features/Articles/DraftPublishHandlerTests.cs`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish the shared draft schema, privacy rules, and service contracts that all user stories depend on.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [X] T004 Add `IsDraft` to `backend/src/Conduit/Domain/Article.cs` and create the corresponding EF migration files in `backend/src/Conduit/Migrations/`
- [X] T005 [P] Exclude drafts from public article queries in `backend/src/Conduit/Features/Articles/List.cs` and `backend/src/Conduit/Features/Articles/Details.cs`
- [X] T006 [P] Enforce backend author ownership in `backend/src/Conduit/Features/Articles/Edit.cs` and `backend/src/Conduit/Features/Articles/Delete.cs`
- [X] T007 [P] Extend draft-aware frontend contracts in `frontend/src/app/features/article/models/article.model.ts`, `frontend/src/app/features/article/models/article-list-config.model.ts`, and `frontend/src/app/features/article/services/articles.service.ts`
- [X] T008 Add authenticated draft route wiring in `frontend/src/app/app.routes.ts` and endpoint registrations in `backend/src/Conduit/Features/Articles/ArticlesController.cs`

**Checkpoint**: Draft schema, privacy boundaries, and shared service contracts are ready.

---

## Phase 3: User Story 1 - Save An Article Draft (Priority: P1) 🎯 MVP

**Goal**: Let an authenticated author save valid article content as a private draft from the existing editor.

**Independent Test**: A logged-in user can save valid editor content as a draft, invalid content is rejected with normal article validation, and the saved draft is not publicly visible.

### Tests for User Story 1 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [X] T009 [P] [US1] Add backend validator coverage for draft save rules in `backend/tests/Conduit.UnitTests/Features/Articles/CreateArticleDataValidatorTests.cs` and `backend/tests/Conduit.UnitTests/Features/Articles/DraftCreateCommandValidatorTests.cs`
- [X] T010 [P] [US1] Add backend handler tests for draft create and draft update flows in `backend/tests/Conduit.UnitTests/Features/Articles/DraftCreateHandlerTests.cs` and `backend/tests/Conduit.UnitTests/Features/Articles/DraftEditHandlerTests.cs`
- [X] T011 [P] [US1] Add frontend draft-save coverage in `frontend/src/app/features/article/services/articles.service.spec.ts` and `frontend/src/app/features/article/pages/editor/editor.component.spec.ts`
- [X] T012 [US1] Add guest and non-owner authorization tests for draft save/update in `backend/tests/Conduit.UnitTests/Features/Articles/DraftCreateHandlerTests.cs` and `backend/tests/Conduit.UnitTests/Features/Articles/DraftEditHandlerTests.cs`

### Implementation for User Story 1

- [X] T013 [US1] Implement the authenticated draft-create endpoint with shared validation in `backend/src/Conduit/Features/Articles/DraftCreate.cs` and `backend/src/Conduit/Features/Articles/ArticlesController.cs`
- [X] T014 [US1] Implement owner-scoped draft update behavior and `UpdatedAt` handling in `backend/src/Conduit/Features/Articles/DraftEdit.cs`
- [X] T015 [US1] Add draft create/update methods to `frontend/src/app/features/article/services/articles.service.ts`
- [X] T016 [US1] Add the `Save Draft` editor action and submit branching in `frontend/src/app/features/article/pages/editor/editor.component.ts` and `frontend/src/app/features/article/pages/editor/editor.component.html`
- [X] T017 [US1] Keep draft-save validation and error rendering aligned with publish behavior in `frontend/src/app/features/article/pages/editor/editor.component.ts` and `frontend/src/app/features/article/pages/editor/editor.component.spec.ts`

**Checkpoint**: Authenticated authors can save valid drafts privately from the editor and receive the same validation failures as publish.

---

## Phase 4: User Story 2 - Review My Drafts (Priority: P2)

**Goal**: Let an authenticated author open a private drafts overview from the main menu and browse only their own drafts.

**Independent Test**: A logged-in user can open `/drafts` from the header, see only their own drafts ordered by most recently updated first, paginate through them, and see an empty state when none exist.

### Tests for User Story 2 ⚠️

- [X] T018 [P] [US2] Add backend list-query coverage for owner-filtered drafts in `backend/tests/Conduit.UnitTests/Features/Articles/DraftListHandlerTests.cs`
- [X] T019 [P] [US2] Add frontend navigation and drafts-overview tests in `frontend/src/app/core/layout/header.component.spec.ts`, `frontend/src/app/features/article/pages/drafts/drafts.component.spec.ts`, and `frontend/src/app/features/article/components/article-list.component.spec.ts`
- [X] T020 [US2] Add guest-access and private-list authorization coverage in `backend/tests/Conduit.UnitTests/Features/Articles/DraftListHandlerTests.cs`

### Implementation for User Story 2

- [X] T021 [US2] Implement the owner-scoped draft list endpoint in `backend/src/Conduit/Features/Articles/DraftList.cs` and `backend/src/Conduit/Features/Articles/ArticlesController.cs`
- [X] T022 [US2] Implement the authenticated drafts overview route and page in `frontend/src/app/app.routes.ts`, `frontend/src/app/features/article/pages/drafts/drafts.component.ts`, and `frontend/src/app/features/article/pages/drafts/drafts.component.html`
- [X] T023 [US2] Add the authenticated `Drafts` navigation item in `frontend/src/app/core/layout/header.component.html` and `frontend/src/app/core/layout/header.component.spec.ts`
- [X] T024 [US2] Integrate draft pagination, ordering, and empty-state rendering in `frontend/src/app/features/article/pages/drafts/drafts.component.ts` and `frontend/src/app/features/article/components/article-list.component.ts`

**Checkpoint**: Authenticated users can reach a private, paginated drafts overview from the main menu and guests cannot access it.

---

## Phase 5: User Story 3 - Continue Working On A Draft (Priority: P3)

**Goal**: Let an authenticated author reopen an owned draft, continue editing it, and publish it through the existing article flow.

**Independent Test**: A logged-in user can open an owned draft from `/drafts`, resume editing in the existing editor, save again, publish it, and see it disappear from draft-only views while unauthorized users remain blocked.

### Tests for User Story 3 ⚠️

- [X] T025 [P] [US3] Add backend coverage for draft load and publish flows in `backend/tests/Conduit.UnitTests/Features/Articles/DraftDetailsHandlerTests.cs` and `backend/tests/Conduit.UnitTests/Features/Articles/DraftPublishHandlerTests.cs`
- [X] T026 [P] [US3] Add frontend resume-and-publish coverage in `frontend/src/app/features/article/services/articles.service.spec.ts`, `frontend/src/app/features/article/pages/editor/editor.component.spec.ts`, and `frontend/src/app/features/article/pages/drafts/drafts.component.spec.ts`
- [X] T027 [US3] Add unauthorized draft load/publish coverage in `backend/tests/Conduit.UnitTests/Features/Articles/DraftDetailsHandlerTests.cs`, `backend/tests/Conduit.UnitTests/Features/Articles/DraftPublishHandlerTests.cs`, and `backend/tests/Conduit.UnitTests/Features/Articles/EditHandlerTests.cs`

### Implementation for User Story 3

- [X] T028 [US3] Implement the owner-scoped draft details endpoint in `backend/src/Conduit/Features/Articles/DraftDetails.cs` and `backend/src/Conduit/Features/Articles/ArticlesController.cs`
- [X] T029 [US3] Implement draft publish transition and timestamp restamping in `backend/src/Conduit/Features/Articles/DraftPublish.cs`
- [X] T030 [US3] Add draft details and publish methods to `frontend/src/app/features/article/services/articles.service.ts`
- [X] T031 [US3] Load owned drafts into the existing editor flow in `frontend/src/app/features/article/pages/editor/editor.component.ts`
- [X] T032 [US3] Link draft overview items to resume editing and publish completion behavior in `frontend/src/app/features/article/pages/drafts/drafts.component.ts` and `frontend/src/app/features/article/pages/drafts/drafts.component.html`

**Checkpoint**: Owned drafts can be resumed and published end-to-end without exposing private draft content to other users.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Finish regression coverage, documentation alignment, and required validation gates across the feature.

- [X] T033 [P] Add public-surface regression coverage for excluding drafts in `backend/tests/Conduit.UnitTests/Features/Articles/ListHandlerTests.cs` and `backend/tests/Conduit.UnitTests/Features/Articles/DetailsHandlerTests.cs`
- [X] T034 [P] Update feature walkthrough details in `specs/001-article-drafts/quickstart.md` and `specs/001-article-drafts/plan.md` if implementation paths or UX copy change during delivery
- [X] T035 Run backend validation commands referenced by `specs/001-article-drafts/quickstart.md`
- [X] T036 Run frontend validation commands referenced by `specs/001-article-drafts/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; starts immediately.
- **Foundational (Phase 2)**: Depends on Setup; blocks all user stories until draft schema, privacy filters, ownership enforcement, and shared contracts are in place.
- **User Story 1 (Phase 3)**: Starts after Foundational; delivers the MVP draft-save workflow.
- **User Story 2 (Phase 4)**: Starts after Foundational; can be built independently with seeded drafts but benefits from the draft-create workflow from US1.
- **User Story 3 (Phase 5)**: Depends on Foundational and builds on the draft entity/private-route behavior established for US1 and US2.
- **Polish (Phase 6)**: Starts after the desired user stories are complete.

### User Story Dependencies

- **US1 (P1)**: No dependencies beyond Foundational.
- **US2 (P2)**: No hard dependency on US1 for implementation, but it shares the same draft entity and private endpoint surface.
- **US3 (P3)**: Depends on the draft save and draft overview capabilities from US1 and US2 to deliver the full resume-and-publish flow.

### Within Each User Story

- Tests MUST be written and fail before implementation.
- Backend handlers and validators should land before frontend consumers rely on them.
- Service methods should land before component wiring.
- Story-specific validation should run before moving to the next phase.

### Parallel Opportunities

- `T002` and `T003` can run in parallel after `T001` starts the file scaffolding pass.
- `T005`, `T006`, and `T007` can run in parallel during Foundational work.
- Within each user story, backend tests and frontend tests marked `[P]` can be developed in parallel.
- Within US1 and US3, backend endpoint implementation and frontend service implementation can proceed in parallel once tests are in place.
- Within US2, the backend draft-list handler and the frontend drafts page/header work can proceed in parallel after the contract is fixed.

---

## Parallel Example: User Story 1

```text
Task: "Add backend handler tests for draft create and draft update flows in backend/tests/Conduit.UnitTests/Features/Articles/DraftCreateHandlerTests.cs and backend/tests/Conduit.UnitTests/Features/Articles/DraftEditHandlerTests.cs"
Task: "Add frontend draft-save coverage in frontend/src/app/features/article/services/articles.service.spec.ts and frontend/src/app/features/article/pages/editor/editor.component.spec.ts"

Task: "Implement the authenticated draft-create endpoint with shared validation in backend/src/Conduit/Features/Articles/DraftCreate.cs and backend/src/Conduit/Features/Articles/ArticlesController.cs"
Task: "Add draft create/update methods to frontend/src/app/features/article/services/articles.service.ts"
```

## Parallel Example: User Story 2

```text
Task: "Implement the owner-scoped draft list endpoint in backend/src/Conduit/Features/Articles/DraftList.cs and backend/src/Conduit/Features/Articles/ArticlesController.cs"
Task: "Implement the authenticated drafts overview route and page in frontend/src/app/app.routes.ts, frontend/src/app/features/article/pages/drafts/drafts.component.ts, and frontend/src/app/features/article/pages/drafts/drafts.component.html"
Task: "Add the authenticated Drafts navigation item in frontend/src/app/core/layout/header.component.html and frontend/src/app/core/layout/header.component.spec.ts"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Validate draft save behavior with backend/frontend tests and stack builds.
5. Stop for review if only MVP draft-save support is needed.

### Incremental Delivery

1. Deliver draft save privately through US1.
2. Add the drafts overview and navigation through US2.
3. Add draft resume and publish transition through US3.
4. Finish with Phase 6 regression coverage and validation gates.

### Parallel Team Strategy

1. One developer handles backend schema/privacy foundations while another extends frontend contracts and route scaffolding.
2. After Foundational work, split backend and frontend tasks within each user story using the `[P]` tasks as the handoff points.
3. Rejoin for Phase 6 validation once all targeted stories are complete.

---

## Notes

- `[P]` tasks touch separate files and can proceed in parallel.
- `[US1]`, `[US2]`, and `[US3]` preserve traceability from tasks back to user stories.
- The plan intentionally treats backend ownership enforcement as part of this feature because private drafts cannot rely on frontend-only authorization.
- Validation for this repository is unit-test and build based; do not add frontend E2E tasks.
