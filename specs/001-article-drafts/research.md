# Research: Article Drafts

## Decision 1: Persist drafts in the existing `Article` table with an `IsDraft` flag
- Decision: Extend the existing `Article` entity and schema with an `IsDraft` boolean instead of introducing a separate draft table or aggregate.
- Rationale: Drafts reuse the same article validation rules, author ownership, tag relationships, and editor fields as published articles. A single entity keeps create/edit/publish logic close to the existing handlers and minimizes frontend model churn.
- Alternatives considered: A dedicated `DraftArticle` table was rejected because it would duplicate article fields, tag mapping, validation, and publication mapping. A richer status enum was rejected because the requested lifecycle only needs `draft` and `published` states.

## Decision 2: Expose dedicated authenticated draft endpoints while keeping public article endpoints draft-free
- Decision: Add authenticated draft-specific endpoints for listing, loading, saving, updating, and publishing drafts; continue to reserve the existing public article endpoints for published articles.
- Rationale: Public article routes already back feeds and article pages. Draft-specific routes keep private content out of those paths by construction and give the frontend a clear owner-only contract for the drafts overview and resume flow.
- Alternatives considered: Overloading `POST /articles` and `PUT /articles/{slug}` with an `isDraft` request flag was rejected because it mixes public and private lifecycle semantics into one contract. Reusing the public details endpoint for draft loading was rejected because it risks exposing private drafts.

## Decision 3: Publish by transitioning the same draft record to a published article and restamping public ordering timestamps
- Decision: The publish action flips the stored article from draft to published on the same record and sets `CreatedAt` and `UpdatedAt` to the publication timestamp.
- Rationale: The specification requires the same draft to become the published article. Restamping the timestamps preserves expected public-feed ordering without adding a separate `PublishedAt` field or changing existing article list sorting logic.
- Alternatives considered: Preserving the original creation timestamp was rejected because long-lived drafts would appear artificially old in public feeds. Adding a new `PublishedAt` field was rejected as unnecessary schema and response expansion for this feature.

## Decision 4: Reuse the existing editor route and form, but load drafts through private draft lookups
- Decision: Keep the current `/editor` and `/editor/:slug` routes and editor form, add a second submit path for `Save Draft`, and make the editor capable of loading owned drafts through the new draft endpoint before falling back to the published-article load path.
- Rationale: This preserves the current user-facing editing surface and minimizes routing churn while still supporting private draft retrieval.
- Alternatives considered: A separate `/drafts/:slug/edit` route was rejected because it duplicates editor navigation and state. A brand-new editor component was rejected because the existing form already matches the requested draft fields and validation behavior.

## Decision 5: Treat owner-only authorization as part of the draft implementation surface
- Decision: Enforce ownership checks in draft load/update/publish handlers and in any touched article edit paths that still rely on frontend-only ownership checks today.
- Rationale: The current frontend editor checks ownership client-side, and the existing `Edit.Handler` does not currently enforce author ownership in the backend. Draft privacy cannot rely on frontend checks.
- Alternatives considered: Leaving authorization unchanged was rejected because it would make private draft access and publication security-defective.
