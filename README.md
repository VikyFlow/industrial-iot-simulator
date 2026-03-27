# Industrial IoT Simulator

This project is a simple Industrial IoT simulator built with .NET.

It includes:

- a web API for receiving telemetry data
- a local test page served by the API
- a separate React frontend
- PowerShell scripts for running and testing the project

## Project Goal

The goal of this project is to simulate how industrial devices can send telemetry data to a backend system.

For now, the API can:

- receive telemetry data
- store telemetry history
- return saved telemetry data
- clear stored telemetry data
- provide a health check endpoint

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- PowerShell

## Solution Structure

- `IndustrialIoT.Api` - API project
- `IndustrialIoT.Application` - application services and contracts
- `IndustrialIoT.Domain` - domain models
- `IndustrialIoT.Infrastructure` - infrastructure and persistence
- `IndustrialIoT.DeviceSimulator` - simulator project
- `IndustrialIoT.Tests` - automated tests
- `scripts` - helper scripts for running and testing
- `frontend` - frontend-related files
- `docs` - project documentation

## Frontend Options

This project currently has two frontend options:

### 1. Built-in Test UI

The API serves a simple HTML page from `IndustrialIoT.Api/wwwroot`.

This option is useful for:

- quick manual tests
- checking that the API is running
- sending sample telemetry without extra setup

Open it at:

```text
http://localhost:5000/
```

### 2. React Frontend

There is also a separate React frontend inside the `frontend` folder.

This option is better if you want:

- a more structured frontend project
- a modern UI built with React
- a frontend separated from the API

## How To Run The API

Open a terminal in the project root and build the API:

```powershell
dotnet build .\IndustrialIoT.Api\IndustrialIoT.Api.csproj
```

Run the API with the provided script:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Run-IndustrialIoTApi.ps1
```

The API runs at:

```text
http://localhost:5000
```

## Run The React Frontend

To start the React frontend:

```powershell
cd .\frontend
npm install
npm run dev
```

The Vite frontend proxies API requests to:

```text
http://localhost:5000
```

This means the backend API should be running before using the React frontend.

## Main Endpoints

### Health Check

```http
GET /health
```

Returns a success response if the API is running.

### Send Telemetry

```http
POST /api/telemetry
```

Example payload:

```json
{
  "deviceId": "6f9619ff-8b86-d011-b42d-00cf4fc964ff",
  "temperatureCelsius": 23.5,
  "pressureBar": 1.2,
  "humidityPercentage": 45.0,
  "recordedAtUtc": "2026-03-27T12:00:00Z"
}
```

If the request is valid, the API returns:

- `HTTP 200 OK`
- a confirmation message: `Telemetry received successfully.`

### Get All Telemetry

```http
GET /api/telemetry
```

Returns all stored telemetry records.

### Get Last Telemetry Record

```http
GET /api/telemetry/last
```

Returns the most recent telemetry record.

### Get Last Telemetry By Device

```http
GET /api/telemetry/{deviceId}/last
```

Returns the latest telemetry record for a specific device.

### Clear Telemetry Data

```http
DELETE /api/telemetry
```

Clears telemetry history and current device status.

## Test With PowerShell

You can send a sample telemetry request with this script:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Test-Telemetry.ps1
```

## Notes

- The API script runs the compiled `.dll` with `dotnet`.
- The default API URL is `http://localhost:5000`.
- The project is structured in layers to keep responsibilities separated.

## Future Improvements

Some possible next steps for the project:

- improve device simulation
- add a dashboard for telemetry visualization
- add more validation and error handling
- expand automated test coverage
