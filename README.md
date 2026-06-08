# Field Map Explorer

Mobile-first full-stack demo for exploring agricultural fields on an interactive map.

This repository is designed as an interview-ready sample that demonstrates:

- Angular 22 + Ionic 8 (mobile UI)
- RxJS-driven state and API flow
- MapLibre GL JS map integration
- ASP.NET Core Web API (.NET 10) + EF Core InMemory
- Clean separation of API, state, and UI concerns

## Tech Stack

- Frontend: Angular, Ionic Angular, TypeScript, RxJS, MapLibre GL JS
- Backend: ASP.NET Core Web API, EF Core InMemory, AutoMapper, Serilog, Swagger
- Testing: xUnit (backend), Angular test runner/Vitest setup (frontend)

## Repository Layout

```text
MapLibre/
├─ backend/
│  ├─ FieldMapExplorer.Api/
│  └─ FieldMapExplorer.Tests/
├─ frontend/
└─ README.md
```

## Prerequisites

- .NET SDK 10+
- Node.js 20+ and npm

## Run the Backend

From repo root:

```bash
cd backend/FieldMapExplorer.Api
dotnet run
```

Default local URLs (from `launchSettings.json`):

- API: `http://localhost:5139`
- Swagger: `http://localhost:5139/swagger`

## Run the Frontend

From repo root:

```bash
cd frontend
npm install
npm start
```

Default local URL:

- App: `http://localhost:4200`

## API Summary

`GET /api/fields`

Supported query parameters:

- `search`
- `cropType`
- `status`
- `minLat`, `minLng`, `maxLat`, `maxLng` (all four required for bbox filtering)

Behavior:

- No filters: returns all seeded fields
- Filters are optional and combinable
- Returns frontend-friendly DTO JSON

## Test Commands

Backend:

```bash
cd backend/FieldMapExplorer.Tests
dotnet test
```

Frontend:

```bash
cd frontend
npm test -- --watch=false
```

## Architecture Notes (Interview Talking Points)

- The frontend keeps API calls in a dedicated service, with view state handled in an RxJS state service.
- The map lifecycle is isolated from page presentation logic.
- The backend returns DTOs (not entities), uses clean filtering logic, and centralizes error handling.
- The project intentionally favors pragmatic simplicity over over-engineering.
