# Quickstart: Article Drafts

## Goal

Validate the draft lifecycle end to end at the feature level using the repository's supported unit-test and build gates.

## Prerequisites

- Backend dependencies restore successfully.
- Frontend dependencies are installed.
- A test user can authenticate through the existing JWT-based flow.

## Manual Feature Walkthrough

### 1. Save a valid draft
1. Sign in as an existing user.
2. Open `/editor`.
3. Enter a valid title, description, body, and optional tags.
4. Choose `Save Draft`.
5. Confirm the article is not visible on public feeds or public profile article lists.

### 2. Reject invalid draft content
1. Stay signed in.
2. Open `/editor`.
3. Leave one or more required fields empty.
4. Choose `Save Draft`.
5. Confirm the same validation errors used for publish are shown and no draft is saved.

### 3. Review drafts from the header
1. While signed in, use the main menu `Drafts` link.
2. Confirm only the current user's drafts are listed.
3. Confirm the list is ordered by most recently updated first.
4. Confirm pagination behaves like the shared article list.
5. If no drafts exist, confirm the empty state explains that there are no saved drafts yet.

### 4. Resume and publish a draft
1. From `/drafts`, open an existing draft.
2. Confirm the editor loads the saved title, description, body, and tags.
3. Update the content and save again.
4. Publish the draft.
5. Confirm navigation lands on the public article page and the item no longer appears in `/drafts`.

### 5. Verify authorization boundaries
1. As a guest, try to open `/drafts` or a draft-resume route.
2. Confirm authentication is required.
3. As a different authenticated user, try to load or publish another user's draft.
4. Confirm the backend denies access and leaves the draft unchanged.

## Required Validation Commands

### Backend
```powershell
cd backend
dotnet test tests/Conduit.UnitTests/
dotnet build Conduit.sln
```

### Frontend
```powershell
cd frontend
npm test
ng build
```

## Required Automated Test Coverage

- Backend unit tests for draft create, draft update, draft publish, draft list filtering, and owner-only authorization.
- Backend validator tests confirming draft save uses the same required fields as publish.
- Frontend service tests for draft API methods and pagination query behavior.
- Frontend component tests for the header link, drafts overview states, and editor save-draft/publish transitions.
