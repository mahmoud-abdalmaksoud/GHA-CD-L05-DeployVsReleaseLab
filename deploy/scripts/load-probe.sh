#!/usr/bin/env bash
set -euo pipefail

# Continuous load probe against POST /api/checkout (2s handler)
# Usage: ./load-probe.sh http://<VPS_IP> 30
TARGET_URL="${1:-http://127.0.0.1:5001}"
DURATION_SEC="${2:-30}"

END_TIME=$(( $(date +%s) + DURATION_SEC ))
TOTAL=0
SUCCESS=0
ERRORS=0
TMP_RESULTS=$(mktemp)

echo "Starting load probe against ${TARGET_URL}/api/checkout for ${DURATION_SEC}s..."

while [ "$(date +%s)" -lt "$END_TIME" ]; do
  (
    CODE=$(curl -sS -o /dev/null -w "%{http_code}" --max-time 10 -X POST "${TARGET_URL}/api/checkout" || echo "000")
    echo "$CODE" >> "$TMP_RESULTS"
  ) &
  sleep 0.25
done

wait

TOTAL=$(wc -l < "$TMP_RESULTS" | tr -d ' ')
SUCCESS=$(grep -c '^200$' "$TMP_RESULTS" || true)
ERRORS=$(( TOTAL - SUCCESS ))

echo "================ LOAD PROBE SUMMARY ================"
echo "Total Requests : $TOTAL"
echo "HTTP 200 OK    : $SUCCESS"
echo "Failed / Non200: $ERRORS"
echo "Status Breakdown:"
sort "$TMP_RESULTS" | uniq -c
rm -f "$TMP_RESULTS"

if [ "$ERRORS" -gt 0 ]; then
  exit 1
fi
