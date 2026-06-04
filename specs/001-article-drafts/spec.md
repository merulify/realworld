# Feature Specification: Article Drafts

**Feature Branch**: `001-add-article-drafts`  
**Created**: 2026-06-04  
**Status**: Draft  
**Input**: User description: "Specify the feature of drafting articles. When writing an article you should gain an extra option besides publishing the article that allows you to save the article as draft. Logged in users should also have an overviewpage with drafts that they can continue working on. This page should be accesible from the main menu (for logged in users). A draft should follow the same validation rules as for a normal article."

## Clarifications

### Session 2026-06-04

- Q: How should the drafts overview be ordered and paged? → A: Show only the current user's drafts, ordered by most recently updated first, using the existing article-list pagination defaults.
- Q: What happens to a draft when it is published? → A: Publishing transitions the same owned draft into a normal published article so it disappears from draft-only views immediately.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Save An Article Draft (Priority: P1)

As a logged-in author, I can save an article as a draft from the article editor so I can stop working without publishing it publicly.

**Why this priority**: Saving a draft is the core feature. Without it, there is no value in adding a drafts workflow.

**Independent Test**: A logged-in user can open the editor, enter content that satisfies article validation, choose "save draft," and later find that draft preserved without it appearing in public article surfaces.

**Authentication / Authorization**: Authenticated users only. A user may save drafts only for articles they are creating or drafts they already own. Guests cannot access the draft action.

**Required Test Evidence**: Backend unit tests for draft create/update validation and ownership handling, plus frontend component or service tests covering the extra draft action and validation error handling.

**Acceptance Scenarios**:

1. **Given** a logged-in user is creating an article with valid title, description, body, and tags, **When** they choose to save it as a draft, **Then** the system stores the article as a draft and does not publish it publicly.
2. **Given** a logged-in user enters article data that fails normal article validation, **When** they choose to save it as a draft, **Then** the system rejects the save and shows the same validation errors used for article publishing.
3. **Given** a guest opens a route or action intended for saving drafts, **When** they attempt to use it, **Then** the system requires authentication and does not create a draft.

---

### User Story 2 - Review My Drafts (Priority: P2)

As a logged-in author, I can open a drafts overview page from the main menu so I can see my saved drafts in one place.

**Why this priority**: Authors need a reliable way to find saved drafts, otherwise the save action is difficult to reuse.

**Independent Test**: A logged-in user with at least one draft can navigate from the main menu to the drafts overview, see only their own drafts ordered by most recently updated first, and move through additional pages when needed; a logged-in user with no drafts sees an empty state.

**Authentication / Authorization**: Authenticated users only. Each user can see only their own drafts. Guests do not see the menu entry and cannot open the drafts overview.

**Required Test Evidence**: Backend unit tests for filtering drafts to the current user, plus frontend component tests for logged-in navigation, list rendering, and empty-state behavior.

**Acceptance Scenarios**:

1. **Given** a logged-in user has one or more saved drafts, **When** they open the main menu and choose the drafts entry, **Then** the system shows an overview page listing only that user's drafts ordered by most recently updated first.
2. **Given** a logged-in user has no drafts, **When** they open the drafts overview page, **Then** the system shows an empty state that explains there are no saved drafts yet.
3. **Given** a guest user browses the application, **When** they view the main menu or try to open the drafts overview page directly, **Then** the drafts page remains inaccessible until they authenticate.
4. **Given** a logged-in user has more drafts than fit on one page, **When** they move through the drafts overview, **Then** the system applies the existing article-list pagination defaults while still showing only that user's drafts.

---

### User Story 3 - Continue Working On A Draft (Priority: P3)

As a logged-in author, I can open a saved draft from the drafts overview, continue editing it, and later publish it when ready.

**Why this priority**: The workflow is incomplete unless authors can return to a saved draft and continue from where they left off.

**Independent Test**: A logged-in user can select a draft from the overview, load the saved values into the editor, edit them, save again or publish, and keep ownership protections intact throughout the flow.

**Authentication / Authorization**: Authenticated users only. A user may open, edit, save, or publish only drafts they own. Unauthorized users cannot access another user's draft.

**Required Test Evidence**: Backend unit tests for loading and updating owned drafts and preventing cross-user access, plus frontend component or service tests for resuming a draft into the editor and publishing from draft state.

**Acceptance Scenarios**:

1. **Given** a logged-in user has a saved draft, **When** they open it from the drafts overview, **Then** the editor loads the draft's saved article values for continued editing.
2. **Given** a logged-in user edits one of their drafts, **When** they save it again, **Then** the system updates the same draft rather than creating a separate published article.
3. **Given** a logged-in user finishes editing a valid draft, **When** they choose to publish it, **Then** the system publishes the same draft as a normal article and removes it from their draft-only overview.
4. **Given** a user tries to open or update a draft they do not own, **When** the request is processed, **Then** the system denies access and leaves the draft unchanged.

---

### Edge Cases

- What happens when a user tries to save a draft with the same invalid fields that would block publishing? The save must fail with the same validation feedback as publishing.
- What happens when a guest attempts an authenticated-only action? The system must require authentication before draft save, draft listing, or draft editing is allowed.
- What happens when an authenticated user lacks ownership or permission for the action? The system must deny access to another user's drafts and must not expose draft content.
- What happens when a user publishes a draft and then returns to the drafts overview? The published article must no longer appear in the draft-only overview.
- What happens when a user has many drafts? The overview must remain usable and consistently list only draft items.
- What happens when multiple drafts exist? The drafts overview must show the most recently updated drafts first and preserve that order across pagination.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST allow an authenticated user in the article editor to save a valid article as a draft in addition to publishing it.
- **FR-002**: The system MUST apply the same validation rules to saving a draft as it applies to publishing an article.
- **FR-003**: The system MUST keep draft articles out of public article feeds, public profiles, and other public article discovery surfaces until they are published.
- **FR-004**: The system MUST provide a drafts overview page for authenticated users that lists only drafts owned by the current user.
- **FR-005**: The system MUST provide access to the drafts overview from the main menu when the user is logged in.
- **FR-006**: The system MUST allow an authenticated user to open one of their drafts, continue editing it, and save it again as a draft.
- **FR-007**: The system MUST allow an authenticated user to publish one of their valid drafts through the normal article publishing flow.
- **FR-008**: The system MUST require authentication for every draft create, view, edit, and publish-from-draft action.
- **FR-009**: The system MUST prevent users from viewing or modifying drafts they do not own.
- **FR-010**: The system MUST order the drafts overview by most recently updated draft first and use the existing article-list pagination defaults.
- **FR-011**: The system MUST publish a draft by transitioning the same owned draft into a normal published article so it no longer appears in draft-only views.
- **FR-012**: The system MUST define the authentication state required for each user-facing flow and API interaction.
- **FR-013**: The system MUST define the authorization rules for each protected action, including ownership and permission failures.
- **FR-014**: The system MUST define the unit-test evidence required for every affected backend handler/validator and frontend component/service.

### Key Entities *(include if feature involves data)*

- **Draft Article**: An author-owned article entry that satisfies normal article validation, remains private until publication, tracks last-updated ordering for the drafts overview, and later transitions into a normal published article.
- **Draft Overview Item**: A summary of a user's saved draft used for the private drafts listing, including enough identifying information to reopen the draft for editing and to present drafts in most-recently-updated order.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of authenticated users who enter valid article data can save the article as a draft without publishing it.
- **SC-002**: 100% of draft save attempts that violate normal article validation are rejected with clear validation feedback.
- **SC-003**: 100% of drafts shown on the overview page belong to the logged-in user viewing that page.
- **SC-004**: 100% of users with at least one saved draft can reach the drafts overview from the logged-in main menu in one navigation step.
- **SC-005**: 100% of authorized users can resume an existing draft and continue editing without losing previously saved content.

## Assumptions

- The existing article editor is reused for both creating drafts and resuming drafts.
- Existing JWT authentication and ownership rules remain in force unless this feature explicitly expands them for draft-specific behavior.
- Drafts are private to their owners and are not visible on public article lists, profile pages, or tag-based discovery until published.
- The main menu already has a logged-in navigation area where a drafts link can be added without redefining the broader menu structure.
- The drafts overview page can use the same general article summary patterns already familiar to signed-in users, provided it remains clearly draft-specific.
- The drafts overview reuses the existing article-list pagination defaults instead of introducing a draft-specific paging model.
