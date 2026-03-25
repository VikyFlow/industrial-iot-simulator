# Excalidraw Prompt

Copy and paste the following prompt into Excalidraw AI:

```text
Create a clean software architecture diagram for a simple Industrial IoT Simulator written in .NET.

Use 4 main layers from left to right:
- API
- Application
- Infrastructure
- Domain

Show each class as a box with:
- class or interface name
- main attributes
- main methods

Use different visual styles for:
- Controllers
- Services
- Repositories
- DTOs
- Domain entities
- Interfaces

Add arrows to show dependencies and runtime flow.
Keep the layout readable and not too dense.

Classes and interfaces to include:

1. TelemetryController
Type: Controller
Layer: API
Dependencies:
- ITelemetryIngestionService
- ITelemetryRepository
Methods:
- Task<IActionResult> Get(CancellationToken cancellationToken)
- Task<IActionResult> GetLast(CancellationToken cancellationToken)
- Task<IActionResult> GetLastByDevice(Guid deviceId, CancellationToken cancellationToken)
- Task<IActionResult> Post(TelemetryRequest request, CancellationToken cancellationToken)

2. TelemetryRequest
Type: DTO
Layer: Application
Properties:
- Guid DeviceId
- decimal TemperatureCelsius
- decimal PressureBar
- decimal HumidityPercentage
- DateTime RecordedAtUtc

3. ITelemetryIngestionService
Type: Interface
Layer: Application
Methods:
- Task IngestAsync(TelemetryRequest request, CancellationToken cancellationToken = default)

4. ITelemetryRepository
Type: Interface
Layer: Application
Methods:
- Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default)
- Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
- Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default)
- Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)

5. TelemetryIngestionService
Type: Service
Layer: Infrastructure
Dependencies:
- ITelemetryRepository
- ILogger<TelemetryIngestionService>
Methods:
- Task IngestAsync(TelemetryRequest request, CancellationToken cancellationToken = default)
Important internal behavior:
- creates a new TelemetryRecord
- assigns Guid.NewGuid() to Id
- copies values from TelemetryRequest
- saves through ITelemetryRepository
- logs the received telemetry

6. InMemoryTelemetryRepository
Type: Repository
Layer: Infrastructure
Attributes:
- List<TelemetryRecord> _telemetryRecords
- object _lock
Methods:
- Task AddAsync(TelemetryRecord telemetryRecord, CancellationToken cancellationToken = default)
- Task<IReadOnlyCollection<TelemetryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
- Task<IReadOnlyCollection<TelemetryRecord>> GetLastAsync(CancellationToken cancellationToken = default)
- Task<TelemetryRecord?> GetLastByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
Important internal behavior:
- stores records in memory
- uses lock for thread safety
- filters by DeviceId for device-specific queries

7. DependencyInjection
Type: Static configuration class
Layer: Infrastructure
Methods:
- IServiceCollection AddInfrastructure(IServiceCollection services)
Important registrations:
- ITelemetryRepository -> InMemoryTelemetryRepository as Singleton
- ITelemetryIngestionService -> TelemetryIngestionService as Scoped

8. TelemetryRecord
Type: Domain Entity
Layer: Domain
Properties:
- Guid Id
- Guid DeviceId
- decimal TemperatureCelsius
- decimal PressureBar
- decimal HumidityPercentage
- DateTime RecordedAtUtc

9. Device
Type: Domain Entity
Layer: Domain
Properties:
- Guid Id
- string Name
- string SerialNumber
- string Location
- DeviceStatus Status
- DateTime CreatedAtUtc
- DateTime? LastSeenAtUtc

10. Alarm
Type: Domain Entity
Layer: Domain
Properties:
- Guid Id
- Guid DeviceId
- string Code
- string Message
- bool IsAcknowledged
- DateTime TriggeredAtUtc
- DateTime? AcknowledgedAtUtc

11. DeviceStatus
Type: Enum
Layer: Domain
Values:
- Offline
- Online
- Maintenance
- Faulted

Show these main relationships:
- TelemetryController depends on ITelemetryIngestionService
- TelemetryController depends on ITelemetryRepository
- TelemetryIngestionService depends on ITelemetryRepository
- TelemetryIngestionService creates TelemetryRecord from TelemetryRequest
- InMemoryTelemetryRepository implements ITelemetryRepository
- TelemetryIngestionService implements ITelemetryIngestionService
- TelemetryRecord references DeviceId
- Alarm references DeviceId

Also add a small runtime flow annotation:
POST /api/telemetry -> TelemetryController -> TelemetryIngestionService -> ITelemetryRepository -> InMemoryTelemetryRepository

And another flow annotation:
GET /api/telemetry/{deviceId}/last -> TelemetryController -> ITelemetryRepository -> InMemoryTelemetryRepository

Style:
- modern hand-drawn architecture style
- readable spacing
- grouped by layer
- include short labels on arrows like "calls", "implements", "creates", "returns JSON"
```
