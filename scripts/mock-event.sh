set -euo pipefail
cd "$(dirname "$0")/.."

API_URL="${API_URL:-http://localhost:5000}"

SECRET=$(dotnet user-secrets list --project src/SspQuickBooks.Api | sed -n 's/^Ssp:Webhook = //p')
: "${SECRET:?Ssp:Webhook is not set in user-secrets}"

BODY='{
    "event_id":"0b9a6c1e-4f1d-4a6e-9c55-2d1f0f3e7a10",
    "event":"order.created",
    "timestamp":"2026-05-30T12:00:00+00:00",
    "installation_id":42,
    "data":{
            "order_id":1001,
            "unique_orderid":"ABC12345",
            "table_number":"7",
            "total":48.5
        }
    }'

SIG=$(printf '%s' "$BODY" | openssl dgst -sha256 -hmac "$SECRET" | sed 's/^.* //')

curl -sS -w "\nHTTP %{http_code}\n" -X POST "$API_URL/webhooks/ssp" \
  -H "Content-Type: application/json" \
  -H "X-SSP-Event: order.created" \
  -H "X-SSP-Signature: $SIG" \
  --data-raw "$BODY"
