
# Flight Status Specification

## Unified Status
- OnTime
- Delayed
- Cancelled
- Diverted
- Unknown

## Selection Logic
Latest provider LastUpdatedUtc wins.

## Error Handling
Return Unknown when no provider responds.

## Architecture
- Minimal API
- Service layer
- Provider abstraction
- Dependency Injection
