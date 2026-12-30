# PREREQUISITES — Lesson 05

## Local Workstation
- .NET 10 SDK
- Node.js 22+ LTS (for Angular builds if building locally)
- Docker Desktop (optional locally, required on VPS)
- Git + GitHub CLI (`gh`)

## GitHub Repository (Public Disposable Repo)
Create a `production` Environment in **Settings → Environments** with:
- **Environment Secrets:**
  - `VPS_SSH_KEY` (private Ed25519 key for `deployer` user on Production VPS — NEVER commit!)
- **Environment Variables:**
  - `VPS_HOST` (Production VPS IP or domain)
  - `VPS_USER` (`deployer`)
  - `VPS_KNOWN_HOSTS` (output of `ssh-keyscan -H <VPS_HOST>`)
  - `APP_PUBLIC_URL` (e.g. `http://<VPS_HOST>`)

## Production VPS (Ubuntu 22.04/24.04)
- Docker Engine + Docker Compose v2 + Nginx installed
- Non-root `deployer` user in `docker` group with least-privilege `sudoers` for `nginx -t` and `systemctl reload nginx`
- Directory `/opt/ticketflow-l05/config` owned by `deployer`
