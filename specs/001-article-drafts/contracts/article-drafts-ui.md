# UI Contract: Article Drafts

## Navigation

### Main Header
- Add a `Drafts` navigation item for authenticated users in the main menu.
- The item routes to `/drafts`.
- Guests do not see the `Drafts` item.
- If the implementation mirrors existing protected-nav behavior during temporary auth unavailability, the route guard still remains authoritative.

## Routes

### `/drafts`
- Authenticated-only page.
- Displays the current user's drafts ordered by most recently updated first.
- Uses the same pagination behavior already used by the shared article-list UX.
- Empty state copy should explain that there are no saved drafts yet.

### `/editor`
- Existing authenticated article editor route.
- Adds a second primary action: `Save Draft`.
- Publish behavior remains available.

### `/editor/:slug`
- Existing authenticated editor route reused for both published-article editing and draft resume.
- When opened from the drafts overview, the editor must load the user's private draft content and tags.
- Unauthorized users are redirected away from protected draft content.

## Editor Behavior

- `Save Draft` submits the same required fields as publish.
- Validation errors render through the existing error list surface.
- Saving a draft keeps the user in an editing flow rather than navigating to a public article page unless the UX explicitly confirms success and redirects back to drafts.
- Publishing from a resumed draft navigates to the public article page after success.

## Draft Overview Item Behavior

- Each draft item must provide an affordance to continue editing.
- Drafts display enough summary information to distinguish multiple saved drafts.
- Pagination and loading states should reuse existing article-list patterns where practical.
