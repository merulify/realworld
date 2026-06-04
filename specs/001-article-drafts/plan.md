# Implementation Plan: Article Drafts

**Branch**: `001-add-article-drafts` | **Date**: 2026-06-04 | **Spec**: `/specs/001-article-drafts/spec.md`
**Input**: Feature specification from `/specs/001-article-drafts/spec.md`

## Summary

Add a private article-draft lifecycle on top of the existing article model and editor flow. The implementation extends the backend `Article` entity with draft state, introduces authenticated draft-management endpoints, keeps public article/feed/profile surfaces draft-free, adds a private `/drafts` overview and header link in the Angular app, and reuses the existing editor for save-draft, resume, and publish-from-draft actions while enforcing owner-only authorization in backend handlers.

## Technical Context

**Language/Version**: C# on .NET SDK 10.0.102 for the backend; TypeScript 5.9 with Angular 21.1 for the frontend  
**Primary Dependencies**: ASP.NET Core, MediatR, Entity Framework Core, FluentValidation, Angular Router, Reactive Forms, HttpClient, RxJS, Vitest  
**Storage**: Relational database managed through Entity Framework Core migrations (`ConduitContext`, `Articles`, related tags/favorites/comments tables)  
**Testing**: xUnit + FluentAssertions + Moq + EF Core InMemory for backend unit tests; Vitest + Angular TestBed + HttpTestingController for frontend unit tests  
**Target Platform**: ASP.NET Core JSON API + Angular SPA in modern browsers
**Project Type**: Web application  
**Performance Goals**: Preserve current editor responsiveness, keep draft queries within the existing paginated article-list behavior (default 20 items), and avoid regressions to public article/feed queries by filtering drafts server-side  
**Constraints**: Draft save must use the same validation rules as publish; draft content must stay owner-private; authenticated users only for draft flows; no frontend E2E validation; backend unit tests/build and frontend unit tests/build are required validation gates  
**Scale/Scope**: One article lifecycle extension, one authenticated list page, one header navigation addition, and shared editor updates across backend and frontend article surfaces

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Design Gate

- PASS: Backend impact is explicit across `backend/src/Conduit/Domain/Article.cs`, `backend/src/Conduit/Features/Articles/`, `backend/src/Conduit/Infrastructure/ConduitContext.cs`, a new migration, and corresponding unit tests in `backend/tests/Conduit.UnitTests/Features/Articles/`.
- PASS: Frontend impact is explicit across `frontend/src/app/app.routes.ts`, `frontend/src/app/core/layout/header.component.html`, `frontend/src/app/features/article/pages/editor/`, `frontend/src/app/features/article/services/articles.service.ts`, a new drafts page, and co-located Vitest specs.
- PASS: Authentication and authorization are defined for all user stories: guests are blocked from draft endpoints and routes, and authenticated non-owners are forbidden from loading, updating, or publishing another user's draft.
- PASS: Validation commands are identified: `cd backend; dotnet test tests/Conduit.UnitTests/`, `cd backend; dotnet build Conduit.sln`, `cd frontend; npm test`, `cd frontend; ng build`.

### Post-Design Gate

- PASS: [research.md](./research.md) resolves the persistence, routing, and publication-transition decisions without reopening clarifications.
- PASS: [data-model.md](./data-model.md) encodes the shared validation rules, private visibility rules, and state transitions required by the constitution.
- PASS: [contracts/article-drafts-api.md](./contracts/article-drafts-api.md) and [contracts/article-drafts-ui.md](./contracts/article-drafts-ui.md) make the auth/authz boundaries and private/public interface split explicit.
- PASS: [quickstart.md](./quickstart.md) includes the required backend/frontend test and build gates plus behavior-level walkthroughs.
- PASS: No constitution deviations require complexity justification.

## Project Structure

### Documentation (this feature)

```text
specs/001-article-drafts/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── article-drafts-api.md
│   └── article-drafts-ui.md
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── src/Conduit/
│   ├── Domain/
│   │   └── Article.cs
│   ├── Features/Articles/
│   │   ├── ArticlesController.cs
│   │   ├── Create.cs
│   │   ├── Edit.cs
│   │   ├── Details.cs
│   │   ├── List.cs
│   │   ├── DraftList.cs
│   │   ├── DraftDetails.cs
│   │   ├── DraftCreate.cs
│   │   ├── DraftEdit.cs
│   │   └── DraftPublish.cs
│   ├── Infrastructure/
│   │   └── ConduitContext.cs
│   └── Migrations/
└── tests/Conduit.UnitTests/Features/Articles/

frontend/
└── src/app/
    ├── app.routes.ts
    ├── core/layout/
    │   └── header.component.html
    └── features/article/
        ├── components/
        │   └── article-list.component.ts
        ├── pages/
      │   ├── editor/
      │   └── drafts/
        ├── services/
        │   └── articles.service.ts
        └── models/
            └── article-list-config.model.ts
```

**Structure Decision**: Keep drafts inside the existing article bounded context on both backend and frontend. The feature extends the current `Article` entity and editor route instead of introducing a separate aggregate or editor flow, and adds draft-specific handlers/pages only where privacy and lifecycle behavior require them.

## Phase 0 Research Summary

- Use a single `Article` record with an `IsDraft` flag rather than a separate draft table.
- Add authenticated draft-specific endpoints instead of overloading the public article contract with draft flags.
- Publish by transitioning the same draft record to a normal article and restamping timestamps to preserve public ordering.
- Reuse `/editor` and `/editor/:slug` with private draft lookup support instead of creating a second editor route.
- Treat backend owner-only authorization as part of the feature because the current edit surface cannot remain frontend-enforced for private drafts.

## Phase 1 Design Summary

### Data Model

- Extend `Article` with `IsDraft` and private/public visibility rules.
- Reuse existing tag, favorite, comment, and author relationships while restricting draft exposure to owner-only endpoints.
- Add a draft overview projection ordered by `UpdatedAt DESC` and paged with existing defaults.

### Contracts

- API: owner-authenticated draft create/list/details/update/publish endpoints plus explicit impact on public article endpoints.
- UI: authenticated `Drafts` navigation entry, `/drafts` overview route, and shared editor behavior for save/resume/publish.

### Implementation Outline

1. Backend schema and domain updates
   - Add `IsDraft` to `Article` and create an EF migration.
   - Update queries so public list/feed/details exclude drafts.
2. Backend draft application layer
   - Add draft list/details/create/update/publish handlers and controller actions.
   - Add backend ownership enforcement for touched edit/publish paths.
   - Add/update unit tests for validators, handlers, filtering, and forbidden access.
3. Frontend draft workflow
   - Extend `ArticlesService` with draft methods.
   - Add `Save Draft` in the editor and private draft loading behavior.
   - Add `/drafts` route/page and authenticated header navigation link.
   - Add co-located component/service tests for editor, header, and drafts overview behavior.
4. Validation
   - Run backend unit tests and build.
   - Run frontend unit tests and build.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No constitution violations identified.
