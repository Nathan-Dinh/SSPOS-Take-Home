#!/usr/bin/env bash
# Terminal tool for local testing: set up user-secrets, start the API,
# and send signed mock webhooks to any URL (localhost, ngrok or custom).
#
# Usage: Task-D/_scripts/dev-console.sh          (TARGET_URL env overrides the default target)
set -uo pipefail

SRC_DIR="$(cd "$(dirname "$0")/.." && pwd)"
API_PROJECT="$SRC_DIR/SSPPOS-Task-D.Api"
RUN_DIR="$SRC_DIR/_scripts/.run"
PID_FILE="$RUN_DIR/api.pid"
LOG_FILE="$RUN_DIR/api.log"
TARGET_URL="${TARGET_URL:-http://localhost:5000}"
LAST_BODY=""

BOLD=$'\e[1m'; DIM=$'\e[2m'; RED=$'\e[31m'; GREEN=$'\e[32m'; RESET=$'\e[0m'

# ---------- helpers ----------

ask() { # ask <label> <default>
  local reply
  read -r -p "  $1 ${DIM}[$2]${RESET}: " reply
  echo "${reply:-$2}"
}

pause() { read -r -p "  ${DIM}Press Enter to continue...${RESET}" _; }

load_secrets() {
  local list
  list=$(dotnet user-secrets list --project "$API_PROJECT" 2>/dev/null)
  WEBHOOK_SECRET=$(sed -n 's/^Ssp:Webhook = //p' <<< "$list")
  API_KEY=$(sed -n 's/^Ssp:ApiKey = //p' <<< "$list")
  CONNECTION_STRING=$(sed -n 's/^ConnectionStrings:Default = //p' <<< "$list")
}

mask() {
  if [[ -z $1 ]]; then echo "${RED}not set${RESET}"
  elif (( ${#1} <= 6 )); then echo "${GREEN}set${RESET}"
  else echo "${GREEN}${1:0:3}…${1: -3}${RESET}"
  fi
}

new_uuid() { uuidgen | tr '[:upper:]' '[:lower:]'; }

# ---------- secrets ----------

setup_secrets() {
  echo
  echo "  ${BOLD}Set up secrets${RESET} ${DIM}(Enter keeps the current value)${RESET}"
  local value

  read -r -s -p "  Ssp:Webhook (webhook signing secret): " value; echo
  [[ -n $value ]] && dotnet user-secrets set "Ssp:Webhook" "$value" --project "$API_PROJECT" > /dev/null

  read -r -s -p "  Ssp:ApiKey (X-Plugin-Api-Key): " value; echo
  [[ -n $value ]] && dotnet user-secrets set "Ssp:ApiKey" "$value" --project "$API_PROJECT" > /dev/null

  value=$(ask "ConnectionStrings:Default" "${CONNECTION_STRING:-Data Source=sspquickbooks.db}")
  dotnet user-secrets set "ConnectionStrings:Default" "$value" --project "$API_PROJECT" > /dev/null

  load_secrets
  echo "  ${GREEN}Secrets saved.${RESET}"
}

# ---------- target URL ----------

ngrok_url() {
  curl -s --max-time 2 http://127.0.0.1:4040/api/tunnels \
    | grep -o '"public_url":"https[^"]*"' | head -1 | cut -d'"' -f4
}

set_target() {
  echo
  echo "  ${BOLD}Target URL${RESET}"
  echo "  1) http://localhost:5000"
  echo "  2) ngrok tunnel (auto-detect)"
  echo "  3) Custom URL"
  local choice url
  read -r -p "  > " choice
  case $choice in
    1) TARGET_URL="http://localhost:5000" ;;
    2) url=$(ngrok_url)
       if [[ -n $url ]]; then TARGET_URL=$url
       else echo "  ${RED}No ngrok tunnel found on 127.0.0.1:4040.${RESET}"; fi ;;
    3) url=$(ask "URL" "$TARGET_URL"); TARGET_URL="${url%/}" ;;
    *) echo "  ${RED}Unknown option.${RESET}" ;;
  esac
}

# ---------- sending ----------

send() { # send <event> <body>
  if [[ -z $WEBHOOK_SECRET ]]; then
    echo "  ${RED}Ssp:Webhook is not set. Run 'Set up secrets' first.${RESET}"
    return
  fi
  LAST_BODY=$2
  local sig
  sig=$(printf '%s' "$2" | openssl dgst -sha256 -hmac "$WEBHOOK_SECRET" | sed 's/^.* //')

  echo
  echo "  ${DIM}POST $TARGET_URL/webhooks/ssp${RESET}"
  echo "  ${DIM}$2${RESET}"
  curl -sS --max-time 15 -w "\n  HTTP %{http_code}\n" -X POST "$TARGET_URL/webhooks/ssp" \
    -H "Content-Type: application/json" \
    -H "X-SSP-Event: $1" \
    -H "X-SSP-Signature: $sig" \
    --data-raw "$2"
}

build_body() { # build_body <event> <installation_id> <data_json>
  printf '{"event_id":"%s","event":"%s","timestamp":"%s","installation_id":%s,"data":%s}' \
    "$(new_uuid)" "$1" "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "$2" "$3"
}

send_installation_created() {
  echo
  echo "  ${BOLD}installation.created${RESET}"
  local installation plugin org location trial data
  installation=$(ask "installation_id" "16")
  plugin=$(ask "plugin_id" "18")
  org=$(ask "organization_id" "0")
  location=$(ask "location_id" "1000000012")
  trial=$(ask "is_trial (true/false)" "false")
  data=$(printf '{"installation_id":%s,"plugin_id":%s,"organization_id":%s,"location_id":%s,"is_trial":%s,"trial_ends_at":null}' \
    "$installation" "$plugin" "$org" "$location" "$trial")
  send "installation.created" "$(build_body installation.created "$installation" "$data")"
}

send_installation_removed() {
  echo
  echo "  ${BOLD}installation.removed${RESET}"
  local installation data
  installation=$(ask "installation_id" "16")
  data=$(printf '{"installation_id":%s}' "$installation")
  send "installation.removed" "$(build_body installation.removed "$installation" "$data")"
}

send_custom() {
  echo
  echo "  ${BOLD}Custom event${RESET}"
  local event installation data
  event=$(ask "event" "installation.created")
  installation=$(ask "installation_id" "16")
  data=$(ask "data (JSON object)" "{}")
  send "$event" "$(build_body "$event" "$installation" "$data")"
}

trigger_end_of_day_summary() {
  echo
  echo "  ${BOLD}End-of-day summary${RESET} ${DIM}(POST $TARGET_URL/testing/end-of-day-summaries)${RESET}"
  local installation location business_date body
  installation=$(ask "installation_id" "16")
  location=$(ask "location_id" "1000000012")
  business_date=$(ask "business_date (YYYY-MM-DD)" "$(date +%Y-%m-%d)")
  body=$(printf '{"installationId":%s,"locationId":%s,"businessDate":"%s"}' \
    "$installation" "$location" "$business_date")

  echo
  echo "  ${DIM}$body${RESET}"
  curl -sS --max-time 15 -w "\n  HTTP %{http_code}\n" -X POST "$TARGET_URL/testing/end-of-day-summaries" \
    -H "Content-Type: application/json" \
    --data-raw "$body"
}

resend_last() {
  if [[ -z $LAST_BODY ]]; then
    echo "  ${RED}Nothing sent yet.${RESET}"
    return
  fi
  local event
  event=$(sed -n 's/.*"event":"\([^"]*\)".*/\1/p' <<< "$LAST_BODY")
  echo "  ${DIM}Resending with the same event_id (the API should ignore it as a duplicate).${RESET}"
  send "$event" "$LAST_BODY"
}

# ---------- API ----------

# Prints the API's PID if it is running.
api_pid() {
  [[ -f $PID_FILE ]] || return 1
  local pid
  pid=$(< "$PID_FILE")
  kill -0 "$pid" 2> /dev/null && echo "$pid"
}

api_status() {
  local pid
  if pid=$(api_pid); then echo "${GREEN}running${RESET} ${DIM}(pid $pid)${RESET}"
  else echo "${RED}stopped${RESET}"
  fi
}

start_api() {
  if api_pid > /dev/null; then
    echo "  API is already running."
    return
  fi
  mkdir -p "$RUN_DIR"

  echo "  Building..."
  if ! dotnet build "$SRC_DIR/SSPPOS-Task-D.slnx" > "$LOG_FILE" 2>&1; then
    echo "  ${RED}Build failed:${RESET}"
    grep -E "error" "$LOG_FILE" | sort -u | head -20
    return
  fi

  # Runs detached from the terminal, so quitting the dev console leaves the API running.
  nohup dotnet run --no-build --project "$API_PROJECT" >> "$LOG_FILE" 2>&1 < /dev/null &
  echo $! > "$PID_FILE"

  echo "  Starting..."
  local url
  for _ in $(seq 1 30); do
    url=$(sed -n 's/.*Now listening on: \(http[^ ]*\).*/\1/p' "$LOG_FILE" | head -1)
    if [[ -n $url ]]; then
      echo "  ${GREEN}API running on $url${RESET} ${DIM}(logs: $LOG_FILE)${RESET}"
      [[ $TARGET_URL == http://localhost:* ]] && TARGET_URL=$url
      return
    fi
    if ! api_pid > /dev/null; then
      echo "  ${RED}API exited during startup. Last log lines:${RESET}"
      tail -n 20 "$LOG_FILE"
      return
    fi
    sleep 1
  done
  echo "  ${DIM}API is still starting. Use 'View logs' to follow it.${RESET}"
}

stop_api() {
  local pid
  if ! pid=$(api_pid); then
    echo "  API is not running."
    rm -f "$PID_FILE"
    return
  fi
  # dotnet run starts the app as a child process, so stop both.
  pkill -TERM -P "$pid" 2> /dev/null
  kill -TERM "$pid" 2> /dev/null
  for _ in $(seq 1 10); do
    kill -0 "$pid" 2> /dev/null || break
    sleep 1
  done
  if kill -0 "$pid" 2> /dev/null; then
    pkill -KILL -P "$pid" 2> /dev/null
    kill -KILL "$pid" 2> /dev/null
  fi
  rm -f "$PID_FILE"
  echo "  ${GREEN}API stopped.${RESET}"
}

view_logs() {
  if [[ ! -f $LOG_FILE ]]; then
    echo "  No logs yet. Start the API first."
    return
  fi
  echo "  ${DIM}Following $LOG_FILE. Press Ctrl+C to return to the menu (the API keeps running).${RESET}"
  trap ':' INT
  tail -n 100 -f "$LOG_FILE"
  trap - INT
}

# ---------- menu ----------

webhook_test_page() {
  local choice
  while true; do
    echo
    echo "  ${BOLD}Webhook test${RESET}"
    echo "  API:    $(api_status)"
    echo "  Target: $TARGET_URL/webhooks/ssp"
    echo
    echo "  1) Send installation.created"
    echo "  2) Send installation.removed"
    echo "  3) Send custom event"
    echo "  4) Resend last event"
    echo "  5) Set target URL"
    echo "  b) Back"
    read -r -p "  > " choice || exit 0
    case $choice in
      1) send_installation_created; pause ;;
      2) send_installation_removed; pause ;;
      3) send_custom; pause ;;
      4) resend_last; pause ;;
      5) set_target ;;
      b|B) return ;;
      *) echo "  ${RED}Unknown option.${RESET}" ;;
    esac
  done
}

main_menu() {
  echo
  echo "  ${BOLD}SSPPOS Task-D dev console${RESET}"
  echo "  API:     $(api_status)"
  echo "  Secrets: Ssp:Webhook $(mask "$WEBHOOK_SECRET")  Ssp:ApiKey $(mask "$API_KEY")  ConnectionStrings:Default $(mask "$CONNECTION_STRING")"
  echo
  echo "  1) Set up secrets"
  echo "  2) Webhook test"
  echo "  3) Trigger end-of-day summary"
  echo "  4) Start API (background)"
  echo "  5) Stop API"
  echo "  6) View logs"
  echo "  q) Quit"
}

load_secrets
while true; do
  main_menu
  read -r -p "  > " choice || exit 0
  case $choice in
    1) setup_secrets ;;
    2) webhook_test_page ;;
    3) trigger_end_of_day_summary; pause ;;
    4) start_api ;;
    5) stop_api ;;
    6) view_logs ;;
    q|Q) exit 0 ;;
    *) echo "  ${RED}Unknown option.${RESET}" ;;
  esac
done
