param(
    [string]$BaseUrl = "http://localhost:5000",
    [string]$DeviceId = "6f9619ff-8b86-d011-b42d-00cf4fc964ff"
)

$ErrorActionPreference = "Stop"

$payload = @{
    deviceId = $DeviceId
    temperatureCelsius = 23.5
    pressureBar = 1.2
    humidityPercentage = 45.0
    recordedAtUtc = [DateTime]::UtcNow.ToString("o")
} | ConvertTo-Json

$response = Invoke-WebRequest `
    -UseBasicParsing `
    -Uri "$BaseUrl/api/telemetry" `
    -Method POST `
    -ContentType "application/json" `
    -Body $payload

Write-Host "HTTP $($response.StatusCode)"
Write-Output $response.Content
