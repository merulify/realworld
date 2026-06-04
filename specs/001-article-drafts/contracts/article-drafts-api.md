# API Contract: Article Drafts

## Overview

The feature adds authenticated draft-management endpoints while keeping existing public article endpoints limited to published articles.

## Authentication Rules

- All draft endpoints require JWT authentication.
- Draft endpoints are owner-only.
- Guest access returns `401 Unauthorized`.
- Authenticated non-owner access returns `403 Forbidden`.

## Endpoints

### `POST /articles/drafts`
Create a new draft.

Request body:
```json
{
  "article": {
    "title": "Draft title",
    "description": "Draft description",
    "body": "Draft body",
    "tagList": ["angular", "dotnet"]
  }
}
```

Response `200`:
```json
{
  "article": {
    "slug": "draft-title",
    "title": "Draft title",
    "description": "Draft description",
    "body": "Draft body",
    "tagList": ["angular", "dotnet"],
    "createdAt": "2026-06-04T12:00:00Z",
    "updatedAt": "2026-06-04T12:00:00Z",
    "favorited": false,
    "favoritesCount": 0,
    "author": {
      "username": "jake",
      "bio": "...",
      "image": null,
      "following": false
    }
  }
}
```

Behavior:
- Applies the same validation rules as article publishing.
- Does not expose the draft in public article endpoints.

### `GET /articles/drafts?limit={n}&offset={n}`
List drafts for the current user.

Response `200`:
```json
{
  "articles": [
    {
      "slug": "draft-title",
      "title": "Draft title",
      "description": "Draft description",
      "body": "Draft body",
      "tagList": ["angular"],
      "createdAt": "2026-06-04T12:00:00Z",
      "updatedAt": "2026-06-04T13:00:00Z",
      "favorited": false,
      "favoritesCount": 0,
      "author": {
        "username": "jake",
        "bio": "...",
        "image": null,
        "following": false
      }
    }
  ],
  "articlesCount": 1
}
```

Behavior:
- Returns only drafts owned by the current user.
- Orders results by `updatedAt` descending.
- Uses existing article-list pagination defaults.

### `GET /articles/drafts/{slug}`
Load a single owned draft for editing.

Response `200`:
- Same article envelope shape as other article endpoints.

Errors:
- `401` if not authenticated.
- `403` if authenticated but not the draft owner.
- `404` if the slug does not exist.

### `PUT /articles/drafts/{slug}`
Update an existing owned draft.

Request body:
```json
{
  "article": {
    "title": "Updated title",
    "description": "Updated description",
    "body": "Updated body",
    "tagList": ["angular", "testing"]
  }
}
```

Behavior:
- Applies the same validation rules as article publishing.
- Updates the same draft record in place.
- Refreshes `updatedAt`.

### `POST /articles/drafts/{slug}/publish`
Publish an existing owned draft.

Request body:
```json
{
  "article": {
    "title": "Final title",
    "description": "Final description",
    "body": "Final body",
    "tagList": ["angular", "testing"]
  }
}
```

Response `200`:
- Returns the published article envelope.

Behavior:
- Revalidates the supplied article content with normal article validation.
- Transitions the same owned draft record into a published article.
- Removes the article from draft-only listings.
- Stamps publication time into `createdAt` and `updatedAt`.

## Existing Endpoint Impact

### `GET /articles`
- Must exclude `IsDraft = true` rows.

### `GET /articles/feed`
- Must exclude `IsDraft = true` rows.

### `GET /articles/{slug}`
- Must not expose draft articles publicly.

### `PUT /articles/{slug}` and `DELETE /articles/{slug}`
- Must enforce author ownership on the backend if they do not already do so.
