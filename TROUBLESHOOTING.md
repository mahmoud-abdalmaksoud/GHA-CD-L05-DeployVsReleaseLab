# TROUBLESHOOTING — Lesson 05

## Common Baseline Checks
- **API won't start locally:** Verify `dotnet --list-sdks` shows a `10.0.x` SDK matching `global.json`.
- **Nginx returns 502 Bad Gateway:** Verify container is bound to `127.0.0.1:5001` (`docker ps` + `curl -i http://127.0.0.1:5001/health/ready`).
- **Nginx reload fails:** Always run `sudo nginx -t` first and inspect `/var/log/nginx/error.log`.
- **GHCR pull denied on VPS:** Ensure packages are public on your Public Repo or authenticate via `docker login ghcr.io` using a scoped `read:packages` token.
