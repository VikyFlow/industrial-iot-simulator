# Architecture Overview

## Current Layers

### API

- `TelemetryController`
  - Handles HTTP requests
  - Exposes:
    - `GET /api/telemetry`
    - `GET /api/telemetry/last`
    - `GET /api/telemetry/{deviceId}/last`
    - `POST /api/telemetry`

### Application

- `TelemetryRequest`
  - DTO used for incoming POST requests

- `ITelemetryIngestionService`
  - Contract for ingesting telemetry

- `ITelemetryRepository`
  - Contract for reading and writing telemetry records

### Infrastructure

- `TelemetryIngestionService`
  - Converts `TelemetryRequest` into `TelemetryRecord`
  - Saves the record through the repository
  - Writes a log entry

- `InMemoryTelemetryRepository`
  - Stores telemetry in a private in-memory list
  - Supports:
    - add
    - get all
    - get global last
    - get last by device

- `DependencyInjection`
  - Registers application services in ASP.NET DI

### Domain

- `TelemetryRecord`
- `Device`
- `Alarm`
- `DeviceStatus`

## Main Runtime Flow

### POST Flow

1. Browser or client sends `POST /api/telemetry`
2. `TelemetryController` receives `TelemetryRequest`
3. `TelemetryIngestionService` creates a new `TelemetryRecord`
4. `InMemoryTelemetryRepository` stores it
5. API returns `200 OK`

### GET All Flow

1. Client sends `GET /api/telemetry`
2. `TelemetryController` asks `ITelemetryRepository`
3. Repository returns all saved telemetry records
4. API returns JSON

### GET Last By Device Flow

1. Client sends `GET /api/telemetry/{deviceId}/last`
2. ASP.NET binds `{deviceId}` from the route
3. Controller calls `GetLastByDeviceAsync(deviceId)`
4. Repository filters records by `DeviceId`
5. Repository returns the latest matching record or `null`
6. API returns `200 OK` or `404 Not Found`
