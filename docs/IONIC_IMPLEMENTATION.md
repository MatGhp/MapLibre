# Ionic Implementation Guide (Field Map Explorer)

This document explains how Ionic is used to build a mobile-first experience in this project, including layout, components, and interaction patterns.

## Where Ionic is implemented

Primary files:

- `frontend/src/app/features/field-map/field-map.page.ts`
- `frontend/src/app/features/field-map/field-map.page.html`
- `frontend/src/app/features/field-map/field-map.page.scss`
- `frontend/src/app/features/field-map/components/field-filters/field-filters.component.*`
- `frontend/src/app/features/field-map/components/field-details-card/field-details-card.component.*`

## Ionic architecture approach

The app uses Angular standalone components with Ionic standalone imports.

Example pattern in components:

- Import only required Ionic primitives per component (e.g., `IonHeader`, `IonToolbar`, `IonSelect`, `IonCard`, etc.).
- Keep each component focused:
  - page = composition/orchestration
  - filters = input controls
  - details card = selected field display

This keeps bundle usage explicit and component responsibilities easy to teach.

## Page shell and mobile layout

In `field-map.page.html`:

- Wrapper: `<div class="ion-page">`
- Header area: `ion-header > ion-toolbar > ion-title`
- Body area: `ion-content [scrollY]="false"`

Why `scrollY="false"`?

- The map is the primary interactive surface.
- Prevents the content area from competing with map gestures.
- Overlay sections (loading/error/empty/details) are positioned manually.

## Ionic components used in this feature

### Header

- `ion-header`
- `ion-toolbar`
- `ion-title`

Used to create a native-like mobile top bar.

### Content shell

- `ion-content`

Used as the page body container while still leveraging Ionic page semantics.

### Filter controls

In `FieldFiltersComponent`:

- `ion-searchbar`
- `ion-item`
- `ion-select`
- `ion-select-option`

Design choices:

- `interface="action-sheet"` for mobile-friendly select UX.
- Search emits on `ionInput`; debouncing is handled in RxJS state service, not in the component.

### Loading state

- `ion-spinner`

Rendered as a centered overlay above the map during active fetch.

### Field details panel

In `FieldDetailsCardComponent`:

- `ion-card`
- `ion-card-header`
- `ion-card-title`
- `ion-card-content`
- `ion-chip`
- `ion-label`
- `ion-button` (close action)

This produces a compact, mobile-friendly bottom detail panel.

## Ionic + CSS layout strategy

`field-map.page.scss` uses a flex model with Ionic internals:

1. `ion-page` wrapper for page-level flex semantics.
2. `.field-map-content` configured as flex column.
3. `::part(scroll)` used to style `ion-content`’s shadow scroll part.
4. `map-wrapper` gets `flex: 1` and `min-height: 0`.

Why `min-height: 0` matters:

- It allows flex children to shrink correctly.
- Prevents overflow/layout bugs in nested flex containers.

## Reactive Ionic interaction model

User interactions in Ionic components are propagated upward through outputs:

- `searchChange`
- `cropTypeChange`
- `statusChange`

`FieldMapPage` receives these events and delegates to `FieldMapStateService`, which controls loading/error/data streams consumed back in template with `async` pipe.

This keeps Ionic components simple and mostly presentational.

## UX states implemented with Ionic-compatible overlays

Within map area:

- Loading overlay (`ion-spinner`)
- Error overlay (text + style)
- Empty overlay (friendly message)

Below map:

- Details overlay with `ion-card`, animated slide-up

This creates a mobile app feel rather than a desktop page squeezed into a phone viewport.

## Why this Ionic implementation works well for education

- Demonstrates practical Ionic primitives, not only boilerplate.
- Shows how Ionic and Angular standalone components integrate cleanly.
- Shows clear event flow from UI controls to reactive state.
- Balances Ionic styling with custom CSS where needed for map-heavy screens.

## Recommended next Ionic improvements

1. Add `ion-refresher` for pull-to-refresh behavior.
2. Add `ion-toast` for transient API errors.
3. Add `ion-skeleton-text` placeholders during loading.
4. Add accessibility labels for search/select controls and close button.
5. Extract shared status-color mapping from template into a helper for readability.

## Quick learning checklist

When reviewing this implementation, focus on:

- How Ionic components are scoped per standalone component import list.
- How `ion-content` is customized through `::part(scroll)` for advanced layout control.
- How page-level composition and child-component responsibilities are separated.
- How RxJS state orchestration complements Ionic UI events.
