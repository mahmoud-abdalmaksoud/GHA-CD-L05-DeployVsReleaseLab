# LAB-GUIDE — Lesson 05

## Milestones Overview
1. **Milestone 1 – Dark Launch via Runtime Feature Toggles (.NET 10 + Angular):**
   - Wire `features.json` (`reloadOnChange: true`) + `Microsoft.FeatureManagement` in `Program.cs`.
   - Expose `GET /api/features` and gate `FlashDiscounts` in `/api/events` + Angular `AppComponent`.
   - Mount the config directory (not a single file) in `docker-compose.deploy.yml`.
   - Implement `toggle-feature.yml` and prove runtime flipping without container restart (`StartedAt` unchanged).
2. **Milestone 2 – Traffic Routing via Nginx Header (`X-Release-Channel: preview`):**
   - Implement `map $http_x_release_channel` in `deploy/nginx/nginx-routing.conf`.
   - Complete `cd-deploy-dark.yml` to deploy `preview` on `5002/5102` while `stable` remains on `5001/5101`.
   - Verify `v1` for public traffic and `v2` for `X-Release-Channel: preview`.
3. **Milestone 3 – Graceful Connection Draining Under Live Load:**
   - Configure `HostOptions.ShutdownTimeout` (25s) in `Program.cs` and `stop_grace_period: 30s` in Compose.
   - Run `deploy/scripts/load-probe.sh` against `/api/checkout` during container drain (`nginx -s reload` → drain wait → `docker stop`) and prove **0% dropped requests**.
