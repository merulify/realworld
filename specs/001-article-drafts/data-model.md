# Data Model: Article Drafts

## Entity: Article

Existing entity extended to represent both private drafts and published articles.

| Field | Type | Required | Notes |
|---|---|---:|---|
| `ArticleId` | int | yes | Primary key; existing identifier |
| `Slug` | string | yes | Generated from title; used for edit, draft lookup, and publication URLs |
| `Title` | string | yes | Required for both drafts and published articles |
| `Description` | string | yes | Required for both drafts and published articles |
| `Body` | string | yes | Required for both drafts and published articles |
| `Author` / `AuthorId` | Person | yes | Owner of the article/draft |
| `CreatedAt` | DateTime | yes | For drafts: last publication timestamp basis; reset on publish |
| `UpdatedAt` | DateTime | yes | Updated on every draft save and article edit |
| `ReadCount` | int | yes | Public article metric; drafts remain unread publicly |
| `IsDraft` | bool | yes | `true` for private drafts, `false` for published articles |
| `ArticleTags` | collection | no | Existing many-to-many tag mapping |
| `ArticleFavorites` | collection | no | Existing published-article relation; drafts should not be exposed through favorites |
| `Comments` | collection | no | Existing published-article relation; drafts are not commentable |

### Validation Rules

- `Title` must be non-null and non-empty.
- `Description` must be non-null and non-empty.
- `Body` must be non-null and non-empty.
- `TagList` remains optional.
- Draft saves use the same validation rules as publish requests.

### Visibility Rules

- `IsDraft = true` articles are visible only to their owner via authenticated draft endpoints.
- `IsDraft = false` articles remain visible through the existing public article, feed, profile, and tag flows.
- Non-owners cannot view, edit, or publish another user's draft.

### State Transitions

1. `DraftSaved`
   - New article record is created with `IsDraft = true`.
   - `CreatedAt` and `UpdatedAt` are set to current UTC time.
2. `DraftUpdated`
   - Existing owner draft is updated in place.
   - `UpdatedAt` is set to current UTC time.
3. `Published`
   - Same record transitions to `IsDraft = false`.
   - `CreatedAt` and `UpdatedAt` are reset to publication UTC time so public ordering remains intuitive.

## Projection: Draft Overview Item

Private list projection used by the drafts overview page.

| Field | Type | Source | Notes |
|---|---|---|---|
| `slug` | string | `Article.Slug` | Used to reopen the draft |
| `title` | string | `Article.Title` | Primary list label |
| `description` | string | `Article.Description` | Summary text |
| `updatedAt` | string/date | `Article.UpdatedAt` | Drives most-recently-updated ordering |
| `tagList` | string[] | `Article.TagList` | Optional list preview |
| `author` | profile | `Article.Author` | Present for envelope compatibility; always current user |

### Query Rules

- Filter: `Author == current user` and `IsDraft == true`
- Order: `UpdatedAt DESC`
- Pagination: existing article-list defaults (`limit` default 20, `offset` default 0)

## Affected Relationships

- `Person 1 -> many Articles`: unchanged, but private draft queries are restricted to the current user.
- `Article many <-> many Tag`: unchanged and reused for draft save/update.
- `Article 1 -> many Comment`: unchanged in schema; draft flows do not create or expose comments.
- `Article many <-> many Favorites`: unchanged in schema; draft flows do not expose favorite actions.
