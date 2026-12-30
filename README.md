# GHA-CD-L05-DeployVsReleaseLab

Independent starter lab for **Lesson 05 – Separating Deployment from Release: Feature Toggles, Traffic Routing & Graceful Draining**.

## Baseline Contents
- `src/TicketFlow.Api/`: .NET 10 ASP.NET Core Web API with `/health/live`, `/health/ready`, `/api/version`, `/api/events`, and `/api/checkout` (2s simulated workload).
- `src/ticketflow-web/`: Lightweight Angular SPA with Build-Once runtime `assets/config.json`.
- `tests/TicketFlow.Api.Tests/`: xUnit baseline tests.
- `deploy/`: Starter Docker Compose, Nginx routing config, `features.json`, and `load-probe.sh`.
- `.github/workflows/`: Working `ci-baseline.yml` + skeletons for `cd-deploy-dark.yml` and `toggle-feature.yml`.

## Local Baseline Check
```powershell
dotnet test tests/TicketFlow.Api.Tests/TicketFlow.Api.Tests.csproj
dotnet run --project src/TicketFlow.Api/TicketFlow.Api.csproj
```
Then open `http://localhost:5000/api/events` (or the port printed by Kestrel).
