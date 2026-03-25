# Best Practices

## Keep The Layers Clear

- Controllers should handle HTTP, not business logic.
- Services should contain application logic.
- Repositories should handle storage and retrieval.
- Domain entities should represent the core business data.

## Prefer Small, Clear Steps

- Add one endpoint at a time.
- Add one repository method only when a feature really needs it.
- Do not introduce a database until the in-memory flow is fully clear.

## Separate DTOs From Domain Entities

- Use request DTOs for incoming API payloads.
- Use domain entities for internal storage and business logic.
- Do not store request DTOs directly when they represent transport-only data.

## Keep Repository Logic Simple

- If storage is in memory, use readable filtering and selection logic.
- Prefer obvious LINQ over clever code.
- Return `null` when a single record may not exist.

## Keep Controllers Readable

- Use route attributes that clearly show the endpoint shape.
- Use meaningful action names like `Get`, `GetLast`, `GetLastByDevice`, `Post`.
- Return `NotFound()` when a requested resource does not exist.

## Keep Comments Useful

- Add comments only when they help explain intent.
- Do not comment every obvious line.
- Prefer comments that explain why, not only what.

## Organize Frontend Files

- Keep HTML for structure
- Keep CSS for style
- Keep JavaScript for behavior
- Avoid mixing all three in the same file when the page starts growing

## Suggested Growth Path

When the project grows, add features in this order:

1. stabilize current telemetry flow
2. improve tests
3. add device-oriented queries
4. add alarm-related flows
5. only later consider persistence outside memory
