# Industrial Telemetry Service

Personal C#/.NET 8 minimal API prototype for temperature monitoring. Versioned REST ingestion, duplicate rejection, thread-safe in-memory storage and per-asset half-open time-window count/min/max/average queries. Health endpoint and multi-stage non-root container configuration.

Run `dotnet run`; verify `dotnet run -- --self-test`. POST /api/v1/readings with Id, Asset, Timestamp, Value, Unit (C). GET /api/v1/assets/pump/summary?from=...&to=...

Synthetic data only. No device protocol or live equipment integration. Storage resets on restart. No authentication, persistence, load testing or Kubernetes deployment is claimed. Container configuration has not been runtime-tested. Not suitable for production or safety control.
