# MapLibre Implementation Guide (Field Map Explorer)

This document explains how MapLibre GL JS is implemented in this project, why each decision was made, and how to extend the map safely.

## Where MapLibre lives in this codebase

Primary files:

- `frontend/src/app/features/field-map/components/map-view/map-view.component.ts`
- `frontend/src/app/features/field-map/components/map-view/map-view.component.html`
- `frontend/src/app/features/field-map/components/map-view/map-view.component.scss`
- `frontend/src/app/features/field-map/field-map.page.html`
- `frontend/src/app/core/services/field-map-state.service.ts`

## High-level architecture

The map is intentionally isolated in `MapViewComponent`.

- Parent page (`FieldMapPage`) handles presentation and feature composition.
- State service (`FieldMapStateService`) handles reactive fetching and filter state.
- `MapViewComponent` receives a plain `fields` array and emits `fieldSelected` events.

This separation keeps map rendering logic independent from API and UI orchestration.

## Data flow to the map

1. User changes filters/search in `FieldFiltersComponent`.
2. `FieldMapPage` forwards values to `FieldMapStateService`.
3. `FieldMapStateService.fields$` emits updated field arrays.
4. Template binds `fields$` into `<app-map-view [fields]="...">`.
5. `MapViewComponent.ngOnChanges` re-renders markers.
6. Clicking a marker emits `fieldSelected` to show details card.

## Map lifecycle implementation

### 1) Map creation (`ngOnInit`)

In `MapViewComponent.ngOnInit()`:

- Creates `MapLibreMap` with container from `@ViewChild`.
- Uses style URL: `https://tiles.openfreemap.org/styles/liberty`.
- Sets initial center/zoom (`[11.08, 48.46]`, `zoom: 10`).
- Adds `NavigationControl` at top-right.

Why this matters:

- Keeps initialization in one predictable lifecycle hook.
- Avoids recreating the map when only data changes.

### 2) Marker updates (`ngOnChanges`)

In `ngOnChanges`:

- Watches for `fields` changes.
- Calls `renderMarkers()` only when map already exists.

Why this matters:

- Angular input changes are the trigger for map data updates.
- Prevents race conditions where markers are added before map init.

### 3) Cleanup (`ngOnDestroy`)

In `ngOnDestroy`:

- Calls `this.map?.remove()`.

Why this matters:

- Properly disposes map listeners, canvas, and internal resources.
- Prevents memory leaks when navigating between views.

## Marker rendering strategy

Inside `renderMarkers()`:

1. Remove all previous markers (`marker.remove()`).
2. Return early when `fields.length === 0`.
3. Create a `LngLatBounds` accumulator.
4. For each field:
   - Create a custom DOM marker element (`div.field-marker`).
   - Set title for native tooltip (`el.title = field.name`).
   - Create and place marker with `[longitude, latitude]`.
   - Register click handler to emit selected field.
   - Extend bounds with marker coordinates.
5. Fit map to all markers with padding and animation.

Current fit behavior:

- `padding: 60`
- `maxZoom: 14`
- `duration: 600`

This creates a pleasant “zoom to data” experience after each data refresh.

## Styling and layout

`map-view.component.scss` ensures the map container fills its parent:

- `:host { width: 100%; height: 100%; }`
- `.map-container { width: 100%; height: 100%; }`

The parent page (`field-map.page.scss`) controls the available vertical space with a flex layout. This is important because MapLibre needs a real, non-zero container size.

## Reactive behavior behind map updates

`FieldMapStateService` uses RxJS operators:

- `combineLatest` to combine search/crop/status filters
- `debounceTime(300)` + `distinctUntilChanged` for stable search requests
- `switchMap` to cancel stale API calls
- `catchError` to recover and show error state
- `finalize` to control loading indicator
- `shareReplay(1)` to share latest dataset

The map itself stays stateless regarding business data: it just renders what it receives.

## Why this implementation is interview-friendly

- Clear separation of concerns (state vs map vs page UI).
- Angular lifecycle hooks used correctly for third-party imperative library.
- Explicit cleanup logic.
- Reactive state pipeline is easy to reason about.
- Marker click emits domain objects back to UI layer.

## Known limitations (current version)

- Markers are fully rebuilt on each data change (simple but not optimal for huge datasets).
- No clustering yet.
- No polygon layer yet (fields displayed as points only).
- Base style URL is external (requires network availability).

## Recommended next improvements

1. Add marker clustering for larger datasets.
2. Move from DOM markers to GeoJSON source + symbol/circle layers for scale.
3. Add polygon support when backend provides geometry.
4. Add popups with richer content and keyboard accessibility.
5. Add map resize handling if viewport changes dynamically.

## Troubleshooting tips

- If the map is blank, check parent container height/flex settings first.
- If markers don’t update, verify `fields` input changes and `ngOnChanges` execution.
- If map behaves strangely after navigation, verify `ngOnDestroy` cleanup is running.
- If no data appears, inspect API response from `FieldsApiService` and `fields$` output.
