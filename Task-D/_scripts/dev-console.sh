#!/usr/bin/env bash
# Terminal tool for local testing: install the tools, set up user-secrets, the database and ngrok,
# start the API and an ngrok tunnel in the background, send signed mock webhooks
# to any URL (localhost, ngrok or custom) and follow what happened to them.
#
# Usage: Task-D/_scripts/dev-console.sh [command]  (no command opens the menu; "help" lists commands)
#        TARGET_URL env overrides the default target.
# Runs on macOS, Linux, and Windows in Git Bash or WSL.
set -uo pipefail

SRC_DIR="$(cd "$(dirname "$0")/.." && pwd)"
API_PROJECT="$SRC_DIR/SSPPOS-Task-D.Api"
INFRA_PROJECT="$SRC_DIR/SSPPOS-Task-D.Infrastructure"
EF_INSTALL_HINT="dotnet tool install --global dotnet-ef --version 10.*"
DOTNET_DOWNLOAD_URL="https://dotnet.microsoft.com/download/dotnet/10.0"
RUN_DIR="$SRC_DIR/_scripts/.run"
PID_FILE="$RUN_DIR/api.pid"
LOG_FILE="$RUN_DIR/api.log"
NGROK_PID_FILE="$RUN_DIR/ngrok.pid"
NGROK_LOG_FILE="$RUN_DIR/ngrok.log"
NGROK_URL_FILE="$RUN_DIR/ngrok-url"
TARGET_URL="${TARGET_URL:-http://localhost:5000}"
LAST_BODY=""
# The IDs last entered, offered as defaults next time (saved in $IDS_FILE).
IDS_FILE="$RUN_DIR/last-ids"
LAST_INSTALLATION_ID=16
LAST_LOCATION_ID=1000000012

BOLD=$'\e[1m'; DIM=$'\e[2m'; RED=$'\e[31m'; GREEN=$'\e[32m'; RESET=$'\e[0m'

# dotnet global tools (dotnet-ef) install here; add it so a fresh install is found right away.
export PATH="$PATH:$HOME/.dotnet/tools"

case "$(uname -s)" in
  MINGW* | MSYS* | CYGWIN*) OS=windows ;;
  Darwin) OS=mac ;;
  *) OS=linux ;;
esac

# ---------- helpers ----------

ask() { # ask <label> <default>
  local reply
  read -r -p "  $1 ${DIM}[$2]${RESET}: " reply
  echo "${reply:-$2}"
}

pause() { read -r -p "  ${DIM}Press Enter to continue...${RESET}" _; }

confirm() { # confirm <question>: true on Enter or y
  local reply
  read -r -p "  $1 ${DIM}[Y/n]${RESET} " reply
  [[ -z $reply || $reply == [yY]* ]]
}

# Like ask, but repeats the question until the answer is a whole number.
ask_int() { # ask_int <label> <default>
  local value
  while true; do
    value=$(ask "$1" "$2")
    [[ $value =~ ^[0-9]+$ ]] && { echo "$value"; return; }
    echo "  ${RED}Enter a whole number.${RESET}" >&2
  done
}

# Like ask, but repeats the question until the answer is a YYYY-MM-DD date.
ask_date() { # ask_date <label> <default>
  local value
  while true; do
    value=$(ask "$1" "$2")
    [[ $value =~ ^[0-9]{4}-(0[1-9]|1[0-2])-(0[1-9]|[12][0-9]|3[01])$ ]] && { echo "$value"; return; }
    echo "  ${RED}Enter a date as YYYY-MM-DD.${RESET}" >&2
  done
}

# Like ask, but repeats the question until the answer is true or false.
ask_bool() { # ask_bool <label> <default>
  local value
  while true; do
    value=$(ask "$1" "$2" | tr '[:upper:]' '[:lower:]')
    [[ $value == true || $value == false ]] && { echo "$value"; return; }
    echo "  ${RED}Enter true or false.${RESET}" >&2
  done
}

# Formats a decimal from the database with two decimal places.
money() { LC_ALL=C printf '%.2f' "${1:-0}"; }

load_ids() {
  [[ -f $IDS_FILE ]] || return 0
  local key value
  while IFS='=' read -r key value; do
    [[ $value =~ ^[0-9]+$ ]] || continue
    case $key in
      installation_id) LAST_INSTALLATION_ID=$value ;;
      location_id) LAST_LOCATION_ID=$value ;;
    esac
  done < "$IDS_FILE"
}

remember_ids() { # remember_ids <installation_id> [location_id]
  LAST_INSTALLATION_ID=$1
  [[ -n ${2:-} ]] && LAST_LOCATION_ID=$2
  mkdir -p "$RUN_DIR"
  printf 'installation_id=%s\nlocation_id=%s\n' "$LAST_INSTALLATION_ID" "$LAST_LOCATION_ID" > "$IDS_FILE"
}

load_secrets() {
  local list
  list=$(dotnet user-secrets list --project "$API_PROJECT" 2>/dev/null | no_cr)
  WEBHOOK_SECRET=$(sed -n 's/^Ssp:Webhook = //p' <<< "$list")
  API_KEY=$(sed -n 's/^Ssp:ApiKey = //p' <<< "$list")
  CONNECTION_STRING=$(sed -n 's/^ConnectionStrings:Default = //p' <<< "$list")
}

# Prints the names of secrets that are not set, space-separated with a leading space.
missing_secrets() {
  local missing=""
  [[ -z $WEBHOOK_SECRET ]] && missing+=" Ssp:Webhook"
  [[ -z $API_KEY ]] && missing+=" Ssp:ApiKey"
  [[ -z $CONNECTION_STRING ]] && missing+=" ConnectionStrings:Default"
  echo "$missing"
}

mask() {
  if [[ -z $1 ]]; then echo "${RED}not set${RESET}"
  elif (( ${#1} <= 6 )); then echo "${GREEN}set${RESET}"
  else echo "${GREEN}${1:0:3}…${1: -3}${RESET}"
  fi
}

# Random v4 UUID. Uses uuidgen when it exists (macOS, Linux) and openssl otherwise (Git Bash).
new_uuid() {
  if command -v uuidgen > /dev/null; then
    uuidgen | tr '[:upper:]' '[:lower:]'
    return
  fi
  local h
  h=$(openssl rand -hex 16)
  printf '%s-%s-4%s-%x%s-%s\n' "${h:0:8}" "${h:8:4}" "${h:13:3}" $(( 0x${h:16:1} & 3 | 8 )) "${h:17:3}" "${h:20:12}"
}

# Windows programs end lines with \r\n; strip the \r so values and comparisons stay clean.
no_cr() { tr -d '\r'; }

# Copies stdin to the clipboard. Returns non-zero if no clipboard tool is available.
copy_to_clipboard() {
  if command -v pbcopy > /dev/null; then pbcopy
  elif command -v clip.exe > /dev/null; then clip.exe
  elif command -v wl-copy > /dev/null; then wl-copy
  elif command -v xclip > /dev/null; then xclip -selection clipboard
  else return 1
  fi
}

# The Windows PID of a process started from Git Bash (its own PIDs are different).
win_pid() { cat "/proc/$1/winpid" 2> /dev/null || echo "$1"; }

# Stops a process and its children: politely first, then by force after <seconds>.
# Pass "native" when <pid> is already a Windows PID rather than one Git Bash started.
stop_process_tree() { # stop_process_tree <pid> <seconds> [native]
  local pid=$1
  if [[ $OS == windows ]]; then
    local target=$pid
    [[ ${3:-} == native ]] || target=$(win_pid "$pid")
    # Windows console apps ignore a polite stop, so end the whole tree.
    taskkill //F //T //PID "$target" > /dev/null 2>&1
    kill "$pid" 2> /dev/null
    return
  fi
  pkill -TERM -P "$pid" 2> /dev/null
  kill -TERM "$pid" 2> /dev/null
  for _ in $(seq 1 "$2"); do
    kill -0 "$pid" 2> /dev/null || return
    sleep 1
  done
  pkill -KILL -P "$pid" 2> /dev/null
  kill -KILL "$pid" 2> /dev/null
}

# ---------- tools ----------

# Reads the list first: with pipefail, piping into grep -q can fail when grep exits early.
has_dotnet10() { grep -q '^10\.' <<< "$(dotnet --list-sdks 2> /dev/null)"; }
has_brew() { command -v brew > /dev/null; }
has_winget() { command -v winget > /dev/null; }

# Prints the required tools that are missing, space-separated with a leading space.
# ngrok is optional, so it is checked separately.
missing_tools() {
  local tool missing=""
  has_dotnet10 || missing+=" .NET-10-SDK"
  ef_installed || missing+=" dotnet-ef"
  for tool in curl openssl sqlite3; do
    command -v "$tool" > /dev/null || missing+=" $tool"
  done
  echo "$missing"
}

tools_status() {
  local missing
  missing=$(missing_tools)
  if [[ -z $missing ]]; then echo "${GREEN}all installed${RESET}"
  else echo "${RED}missing$missing${RESET}"
  fi
}

# Installs a tool with winget on Windows or Homebrew elsewhere. An empty id skips that manager.
pkg_install() { # pkg_install <name> <winget id> <brew formula> <download page>
  local name=$1 winget_id=$2 formula=$3 page=$4
  if [[ $OS == windows && -n $winget_id ]] && has_winget; then
    echo "  Installing $name with winget..."
    if winget install --id "$winget_id" --exact --silent \
        --accept-source-agreements --accept-package-agreements > /dev/null; then
      echo "  ${GREEN}✓${RESET} $name installed. ${BOLD}Reopen Git Bash${RESET} so it's on your PATH."
      return 0
    fi
    echo "  ${RED}✗${RESET} $name could not be installed. Try: winget install --id $winget_id --exact"
    return 1
  fi
  if [[ $OS != windows && -n $formula ]] && has_brew; then
    echo "  Installing $name with Homebrew..."
    if brew install "$formula" > /dev/null; then
      echo "  ${GREEN}✓${RESET} $name installed"
      return 0
    fi
    echo "  ${RED}✗${RESET} $name could not be installed. Try: brew install $formula"
    return 1
  fi
  echo "  ${RED}✗${RESET} $name: install it from $page"
  return 1
}

install_ngrok() {
  pkg_install ngrok ngrok.ngrok ngrok/ngrok/ngrok https://ngrok.com/download
}

install_tools() { # install_tools [required]: "required" skips the optional ngrok
  echo
  echo "  ${BOLD}Install tools${RESET}"

  if has_dotnet10; then
    echo "  ${GREEN}✓${RESET} .NET 10 SDK"
  elif [[ $OS == windows ]] && has_winget; then
    pkg_install ".NET 10 SDK" Microsoft.DotNet.SDK.10 "" "$DOTNET_DOWNLOAD_URL"
  else
    echo "  ${RED}✗${RESET} .NET 10 SDK: run the installer from $DOTNET_DOWNLOAD_URL, then reopen this console."
  fi

  if ef_installed; then
    echo "  ${GREEN}✓${RESET} dotnet-ef"
  elif ! has_dotnet10; then
    echo "  ${RED}✗${RESET} dotnet-ef: install the .NET 10 SDK first."
  else
    echo "  Installing dotnet-ef..."
    if dotnet tool install --global dotnet-ef --version "10.*" > /dev/null; then
      hash -r
      echo "  ${GREEN}✓${RESET} dotnet-ef installed"
    else
      echo "  ${RED}✗${RESET} dotnet-ef could not be installed. Try: $EF_INSTALL_HINT"
    fi
  fi

  local tool
  for tool in curl openssl; do
    if command -v "$tool" > /dev/null; then
      echo "  ${GREEN}✓${RESET} $tool"
    elif [[ $OS == windows ]]; then
      echo "  ${RED}✗${RESET} $tool: it comes with Git for Windows. Run this console from Git Bash."
    else
      pkg_install "$tool" "" "$tool" "your package manager"
    fi
  done

  if command -v sqlite3 > /dev/null; then
    echo "  ${GREEN}✓${RESET} sqlite3"
  else
    pkg_install sqlite3 SQLite.SQLite sqlite https://sqlite.org/download.html
  fi

  [[ ${1:-} == required ]] && return
  if ngrok_installed; then
    echo "  ${GREEN}✓${RESET} ngrok"
  elif confirm "Install ngrok? It's only needed for real SSP webhooks."; then
    install_ngrok
  fi
}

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

# ---------- ngrok setup ----------

ngrok_installed() { command -v ngrok > /dev/null; }

ngrok_config_file() {
  local file
  file=$(ngrok config check 2> /dev/null | no_cr | sed -n 's/^Valid configuration file at //p')
  # On Windows ngrok prints a C:\ path; Git Bash reads files by its /c/ path.
  [[ -n $file ]] && command -v cygpath > /dev/null && file=$(cygpath -u "$file")
  echo "$file"
}

ngrok_has_authtoken() {
  [[ -n ${NGROK_AUTHTOKEN:-} ]] && return 0
  local file
  file=$(ngrok_config_file)
  [[ -n $file ]] && grep -qE '^[[:space:]]*authtoken:[[:space:]]*[^[:space:]]' "$file"
}

# Prints the reserved ngrok URL saved by 'Set up ngrok', if there is one.
ngrok_reserved_url() {
  [[ -f $NGROK_URL_FILE ]] && cat "$NGROK_URL_FILE"
}

setup_ngrok() {
  echo
  echo "  ${BOLD}Set up ngrok${RESET} ${DIM}(Enter keeps the current value)${RESET}"
  if ! ngrok_installed; then
    echo "  ${RED}ngrok is not installed.${RESET}"
    confirm "Install it now?" && install_ngrok || return
  fi

  local token url
  if ngrok_has_authtoken; then
    echo "  Authtoken: ${GREEN}set${RESET}"
  else
    echo "  Authtoken: ${RED}not set${RESET} ${DIM}(copy it from https://dashboard.ngrok.com/get-started/your-authtoken)${RESET}"
  fi
  read -r -s -p "  ngrok authtoken: " token; echo
  if [[ -n $token ]]; then
    if ngrok config add-authtoken "$token" > /dev/null; then echo "  ${GREEN}Authtoken saved.${RESET}"
    else echo "  ${RED}ngrok could not save the authtoken.${RESET}"
    fi
  fi

  url=$(ask "Reserved URL, e.g. https://name.ngrok-free.dev ('-' for none)" "$(ngrok_reserved_url)")
  mkdir -p "$RUN_DIR"
  case $url in
    ''|-) rm -f "$NGROK_URL_FILE" ;;
    *) [[ $url == http* ]] || url="https://$url"
       echo "${url%/}" > "$NGROK_URL_FILE" ;;
  esac
}

# ---------- database ----------

ef_installed() { dotnet ef --version > /dev/null 2>&1; }

# Runs dotnet ef from the API folder, so a relative SQLite path resolves to the
# same file the running API uses.
run_ef() {
  (cd "$API_PROJECT" && dotnet ef "$@" --project "$INFRA_PROJECT" --startup-project "$API_PROJECT")
}

# Prints the SQLite file the connection string points at.
db_path() {
  local re='[Dd]ata ?[Ss]ource=([^;]+)'
  [[ $CONNECTION_STRING =~ $re ]] || return 1
  local file=${BASH_REMATCH[1]}
  if [[ $file == /* || $file == [A-Za-z]:[\\/]* ]]; then echo "$file"; else echo "$API_PROJECT/$file"; fi
}

db_status() {
  local file
  if [[ -z $CONNECTION_STRING ]]; then echo "${RED}no connection string${RESET}"
  elif ! file=$(db_path); then echo "${DIM}unknown (no Data Source in the connection string)${RESET}"
  elif [[ -f $file ]]; then echo "${GREEN}found${RESET} ${DIM}(${file#"$SRC_DIR"/})${RESET}"
  else echo "${RED}missing${RESET} ${DIM}(${file#"$SRC_DIR"/})${RESET}"
  fi
}

setup_database() {
  echo
  echo "  ${BOLD}Set up database${RESET}"
  if ! ef_installed; then
    echo "  ${RED}dotnet-ef is not installed.${RESET} Install it from Config > Install tools, or with: $EF_INSTALL_HINT"
    return
  fi
  if [[ -z $CONNECTION_STRING ]]; then
    echo "  ${RED}ConnectionStrings:Default is not set. Run Config > Set up secrets first.${RESET}"
    return
  fi

  echo "  Building and setting up the database..."
  local out
  if out=$(run_ef database update 2>&1); then
    echo "  ${GREEN}Database is ready.${RESET} $(db_status)"
  else
    echo "  ${RED}Database setup failed:${RESET}"
    tail -n 20 <<< "$out" | sed 's/^/    /'
  fi
}

# Deletes the database and creates it again from the migrations. All data is lost.
rebuild_database() {
  echo
  echo "  ${BOLD}Rebuild database${RESET}"
  if ! ef_installed; then
    echo "  ${RED}dotnet-ef is not installed.${RESET} Install it from Config > Install tools, or with: $EF_INSTALL_HINT"
    return
  fi
  if [[ -z $CONNECTION_STRING ]]; then
    echo "  ${RED}ConnectionStrings:Default is not set. Run Config > Set up secrets first.${RESET}"
    return
  fi

  local reply
  echo "  This deletes every installation, webhook event and summary in $(db_status)"
  read -r -p "  Delete the database and create it again? [y/N] " reply
  [[ $reply == [yY]* ]] || { echo "  Cancelled."; return; }

  # The running API holds the SQLite file open, so stop it first.
  if api_pid > /dev/null; then
    read -r -p "  The API is running and must be stopped first. Stop it? [y/N] " reply
    [[ $reply == [yY]* ]] || { echo "  Cancelled."; return; }
    stop_api
  fi

  echo "  Deleting the database..."
  local out file
  if ! out=$(run_ef database drop --force 2>&1); then
    echo "  ${RED}Deleting the database failed:${RESET}"
    tail -n 20 <<< "$out" | sed 's/^/    /'
    return
  fi
  # SQLite's side files can outlive the database file.
  if file=$(db_path); then rm -f "$file-wal" "$file-shm" "$file-journal"; fi

  setup_database
}

# ---------- startup checks ----------

startup_checks() {
  echo
  echo "  ${BOLD}Checking setup...${RESET}"

  local tools
  tools=$(missing_tools)
  if [[ -z $tools ]]; then
    echo "  ${GREEN}✓${RESET} Tools: .NET 10 SDK, dotnet-ef, curl, openssl, sqlite3"
  else
    echo "  ${RED}✗${RESET} Missing tools:$tools ${DIM}(sqlite3 is only needed to show webhook status)${RESET}"
    confirm "Install them now?" && install_tools required
  fi

  local missing
  missing=$(missing_secrets)
  if [[ -z $missing ]]; then
    echo "  ${GREEN}✓${RESET} Secrets are set"
  else
    echo "  ${RED}✗${RESET} Missing secrets:$missing"
    confirm "Set them up now?" && setup_secrets
  fi

  local file
  if ! ef_installed; then
    echo "  ${RED}✗${RESET} dotnet-ef is not installed, so the database can't be set up ${DIM}($EF_INSTALL_HINT)${RESET}"
  elif [[ -z $CONNECTION_STRING ]]; then
    echo "  ${RED}✗${RESET} Database: no connection string ${DIM}(set ConnectionStrings:Default first)${RESET}"
  elif file=$(db_path) && [[ ! -f $file ]]; then
    echo "  ${RED}✗${RESET} Database not found ${DIM}(${file#"$SRC_DIR"/})${RESET}"
    confirm "Set it up now?" && setup_database
  else
    echo "  ${GREEN}✓${RESET} Database found"
  fi

  if ! ngrok_installed; then
    echo "  ${RED}✗${RESET} ngrok is not installed ${DIM}(optional: only needed for real SSP webhooks)${RESET}"
    confirm "Install it now?" && install_ngrok && setup_ngrok
  elif ngrok_has_authtoken; then
    echo "  ${GREEN}✓${RESET} ngrok is installed and has an authtoken"
  else
    echo "  ${RED}✗${RESET} ngrok has no authtoken"
    local check
    check=$(ngrok config check 2>&1) || echo "    ${DIM}$check${RESET}"
    confirm "Set up ngrok now?" && setup_ngrok
  fi
}

# ---------- target URL ----------

ngrok_url() {
  curl -s --max-time 2 http://127.0.0.1:4040/api/tunnels \
    | grep -o '"public_url":"https[^"]*"' | head -1 | cut -d'"' -f4
}

set_target() {
  echo
  echo "  ${BOLD}Target URL${RESET}"
  local choice url local_url
  local_url=$(api_url)
  echo "  1) $local_url ${DIM}(this machine's API)${RESET}"
  echo "  2) ngrok tunnel (auto-detect)"
  echo "  3) Custom URL"
  read -r -p "  > " choice
  case $choice in
    1) TARGET_URL=$local_url ;;
    2) url=$(ngrok_url)
       if [[ -n $url ]]; then TARGET_URL=$url
       else echo "  ${RED}No ngrok tunnel found on 127.0.0.1:4040.${RESET}"; fi ;;
    3) url=$(ask "URL" "$TARGET_URL"); TARGET_URL="${url%/}" ;;
    *) echo "  ${RED}Unknown option.${RESET}" ;;
  esac
}

# ---------- webhook status ----------
# The API stores every status change of a webhook as a new row in WebhookDeliveries;
# the row with the highest Sequence for an EventId is its current status.

db_query() { sqlite3 -readonly -separator '|' "$(db_path)" "$1" 2> /dev/null | no_cr; }

# Errors are flattened to one line so they fit the "|"-separated output.
# Status is read from the local database, so it is only shown when the target is
# this machine's API (directly or through its ngrok tunnel).
can_track() {
  command -v sqlite3 > /dev/null || return 1
  local file
  file=$(db_path) && [[ -f $file ]] || return 1
  [[ $TARGET_URL == http://localhost:* || $TARGET_URL == http://127.0.0.1:* || $TARGET_URL == "$(ngrok_url)" ]]
}

delivery_count() { db_query "SELECT COUNT(*) FROM WebhookDeliveries WHERE EventId = '$1';"; }

latest_delivery() { # prints "<status>|<error>"
  db_query "SELECT Status, REPLACE(REPLACE(REPLACE(COALESCE(Error, ''), char(10), ' '), char(13), ''), '|', '/') FROM WebhookDeliveries WHERE EventId = '$1' ORDER BY Sequence DESC LIMIT 1;"
}

status_label() {
  case $1 in
    0) echo "${DIM}Processing${RESET}" ;;
    1) echo "${GREEN}Processed${RESET}" ;;
    2) echo "${RED}Failed${RESET}" ;;
    *) echo "status $1" ;;
  esac
}

event_type_name() {
  case $1 in
    0) echo "installation.created" ;;
    1) echo "installation.removed" ;;
    *) echo "type $1" ;;
  esac
}

# report_delivery <event_id> <http_code> <rows_before_sending>
report_delivery() {
  local id=$1 code=$2 before=$3
  case $code in
    2??) ;;
    000) echo "  ${RED}✗ Could not reach $TARGET_URL.${RESET} Is the API running? (Application > Start API)"; return ;;
    401) echo "  ${RED}✗ Rejected: the signature check failed.${RESET} Does Ssp:Webhook match the secret the API uses?"; return ;;
    403) echo "  ${RED}✗ HTTP 403: something other than the API may have answered.${RESET} ${DIM}On macOS, AirPlay Receiver also uses port 5000.${RESET}"; return ;;
    *) echo "  ${RED}✗ The API returned HTTP $code.${RESET} See Application > View API logs."; return ;;
  esac

  [[ $id =~ ^[A-Za-z0-9._:-]+$ ]] && can_track || return

  # The API stores the event before it answers, so a resend that adds no row was ignored.
  if (( before > 0 )); then
    if [[ $(delivery_count "$id") == "$before" ]]; then
      echo "  ${GREEN}✓ Duplicate ignored${RESET} ${DIM}(status stays $(status_label "$(latest_delivery "$id" | cut -d'|' -f1)")${DIM})${RESET}"
      return
    fi
  fi

  local row status error
  printf "  Waiting for the worker"
  for _ in $(seq 1 20); do
    row=$(latest_delivery "$id")
    if [[ -z $row ]]; then
      echo
      echo "  ${RED}✗ Not stored:${RESET} the API accepted the request but ignored it ${DIM}(unknown event type or invalid payload)${RESET}"
      return
    fi
    status=${row%%|*}
    error=${row#*|}
    case $status in
      1) echo; echo "  ${GREEN}✓ Processed${RESET}"; return ;;
      2) echo; echo "  ${RED}✗ Failed:${RESET} ${error:-no error message}"; return ;;
    esac
    printf "."
    sleep 0.5
  done
  echo
  echo "  ${DIM}Still processing after 10 s. Check Test > Recent webhook events later, or Application > View API logs.${RESET}"
}

# Checks that the local database can be read. Prints why not and returns non-zero otherwise.
require_db() {
  if ! command -v sqlite3 > /dev/null; then
    echo "  ${RED}sqlite3 is not installed.${RESET} Install it from Config > Install tools."
    return 1
  fi
  local file
  if ! file=$(db_path) || [[ ! -f $file ]]; then
    echo "  ${RED}No database.${RESET} Run Config > Set up database."
    return 1
  fi
}

recent_webhook_events() {
  echo
  echo "  ${BOLD}Recent webhook events${RESET} ${DIM}(latest status of the last 10)${RESET}"
  require_db || return

  local rows id type installation status error created
  rows=$(db_query "
    SELECT d.EventId, d.EventType, d.InstallationId, d.Status, REPLACE(REPLACE(REPLACE(COALESCE(d.Error, ''), char(10), ' '), char(13), ''), '|', '/'), substr(d.CreatedAtUtc, 1, 19)
    FROM WebhookDeliveries d
    WHERE d.Sequence = (SELECT MAX(Sequence) FROM WebhookDeliveries WHERE EventId = d.EventId)
    ORDER BY d.Id DESC LIMIT 10;")
  if [[ -z $rows ]]; then
    echo "  No webhook events yet."
    return
  fi
  while IFS='|' read -r id type installation status error created; do
    printf "  %s  %-8s  %-21s  installation %-6s  %s" \
      "${created/T/ }" "${id:0:8}" "$(event_type_name "$type")" "$installation" "$(status_label "$status")"
    [[ -n $error ]] && printf "  ${DIM}%s${RESET}" "${error:0:80}"
    echo
  done <<< "$rows"
}

recent_summaries() {
  echo
  echo "  ${BOLD}Recent end-of-day summaries${RESET} ${DIM}(last 10 updated)${RESET}"
  require_db || return

  local rows date location installation orders subtotal tax tip total updated
  rows=$(db_query "
    SELECT BusinessDate, LocationId, InstallationId, OrderCount, Subtotal, Tax, Tip, Total, substr(UpdatedAtUtc, 1, 16)
    FROM EndOfDaySummaries
    ORDER BY UpdatedAtUtc DESC LIMIT 10;")
  if [[ -z $rows ]]; then
    echo "  No summaries yet. Use Test > Send end-of-day summary."
    return
  fi
  printf "  ${DIM}%-10s  %-12s  %-7s  %6s  %10s  %8s  %8s  %10s  %s${RESET}\n" \
    Date Location Install Orders Subtotal Tax Tips Total "Updated (UTC)"
  while IFS='|' read -r date location installation orders subtotal tax tip total updated; do
    printf "  %-10s  %-12s  %-7s  %6s  %10s  %8s  %8s  %10s  ${DIM}%s${RESET}\n" \
      "$date" "$location" "$installation" "$orders" \
      "$(money "$subtotal")" "$(money "$tax")" "$(money "$tip")" "$(money "$total")" "$updated"
  done <<< "$rows"
}

# ---------- sending ----------

send() { # send <event> <body>
  if [[ -z $WEBHOOK_SECRET ]]; then
    echo "  ${RED}Ssp:Webhook is not set. Run Config > Set up secrets first.${RESET}"
    return
  fi
  LAST_BODY=$2
  local sig event_id before=0 response code body
  sig=$(printf '%s' "$2" | openssl dgst -sha256 -hmac "$WEBHOOK_SECRET" | no_cr | sed 's/^.* //')
  event_id=$(sed -n 's/.*"event_id":"\([^"]*\)".*/\1/p' <<< "$2")
  [[ $event_id =~ ^[A-Za-z0-9._:-]+$ ]] && can_track && before=$(delivery_count "$event_id")

  echo
  echo "  ${DIM}POST $TARGET_URL/webhooks/ssp${RESET}"
  echo "  ${DIM}$2${RESET}"
  response=$(curl -sS --max-time 15 -w '\n%{http_code}' -X POST "$TARGET_URL/webhooks/ssp" \
    -H "Content-Type: application/json" \
    -H "X-SSP-Event: $1" \
    -H "X-SSP-Signature: $sig" \
    --data-raw "$2")
  code=${response##*$'\n'}
  body=${response%$'\n'*}
  [[ $body != "$response" && -n $body ]] && echo "  $body"
  echo "  HTTP $code"
  report_delivery "$event_id" "$code" "${before:-0}"
}

build_body() { # build_body <event> <installation_id> <data_json>
  printf '{"event_id":"%s","event":"%s","timestamp":"%s","installation_id":%s,"data":%s}' \
    "$(new_uuid)" "$1" "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "$2" "$3"
}

send_installation_created() {
  echo
  echo "  ${BOLD}installation.created${RESET}"
  local installation plugin org location trial data
  installation=$(ask_int "installation_id" "$LAST_INSTALLATION_ID")
  plugin=$(ask_int "plugin_id" "18")
  org=$(ask_int "organization_id" "0")
  location=$(ask_int "location_id" "$LAST_LOCATION_ID")
  trial=$(ask_bool "is_trial (true/false)" "false")
  remember_ids "$installation" "$location"
  data=$(printf '{"installation_id":%s,"plugin_id":%s,"organization_id":%s,"location_id":%s,"is_trial":%s,"trial_ends_at":null}' \
    "$installation" "$plugin" "$org" "$location" "$trial")
  send "installation.created" "$(build_body installation.created "$installation" "$data")"
}

send_installation_removed() {
  echo
  echo "  ${BOLD}installation.removed${RESET}"
  local installation data
  installation=$(ask_int "installation_id" "$LAST_INSTALLATION_ID")
  remember_ids "$installation"
  data=$(printf '{"installation_id":%s}' "$installation")
  send "installation.removed" "$(build_body installation.removed "$installation" "$data")"
}

send_end_of_day_summary() {
  echo
  echo "  ${BOLD}End-of-day summary${RESET} ${DIM}(POST $TARGET_URL/testing/end-of-day-summaries)${RESET}"
  local installation location business_date body log_size=0 response code reply
  installation=$(ask_int "installation_id" "$LAST_INSTALLATION_ID")
  location=$(ask_int "location_id" "$LAST_LOCATION_ID")
  business_date=$(ask_date "business_date (YYYY-MM-DD)" "$(date +%Y-%m-%d)")
  remember_ids "$installation" "$location"
  body=$(printf '{"installationId":%s,"locationId":%s,"businessDate":"%s"}' \
    "$installation" "$location" "$business_date")

  echo
  echo "  ${DIM}$body${RESET}"
  echo "  Building the summary (this fetches the day's orders from SSP)..."
  [[ -f $LOG_FILE ]] && log_size=$(wc -c < "$LOG_FILE")
  response=$(curl -sS --max-time 60 -w '\n%{http_code}' -X POST "$TARGET_URL/testing/end-of-day-summaries" \
    -H "Content-Type: application/json" \
    --data-raw "$body" 2> /dev/null)
  code=${response##*$'\n'}
  reply=${response%$'\n'*}
  [[ $reply == "$response" ]] && reply=""

  case $code in
    2??) ;;
    000) echo "  ${RED}✗ Could not reach $TARGET_URL.${RESET} Is the API running? (Application > Start API)"; return ;;
    400) echo "  ${RED}✗ The API rejected the request (HTTP 400).${RESET}"
         [[ -n $reply ]] && echo "    ${DIM}${reply:0:300}${RESET}"
         return ;;
    403) echo "  ${RED}✗ HTTP 403: something other than the API may have answered.${RESET} ${DIM}On macOS, AirPlay Receiver also uses port 5000.${RESET}"; return ;;
    *) echo "  ${RED}✗ The API couldn't build the summary (HTTP $code).${RESET}"
       show_api_error_since "$log_size"
       echo "    ${DIM}Has installation.created been sent for installation $installation and location $location? See Application > View API logs.${RESET}"
       return ;;
  esac

  if ! can_track; then
    echo "  ${GREEN}✓ Summary built (HTTP $code).${RESET} ${DIM}It's saved in the target's own database, so it can't be shown here.${RESET}"
    return
  fi

  local row orders subtotal tax tip total period_start period_end
  row=$(db_query "
    SELECT OrderCount, Subtotal, Tax, Tip, Total, substr(PeriodStartUtc, 1, 16), substr(PeriodEndUtc, 1, 16)
    FROM EndOfDaySummaries
    WHERE InstallationId = $installation AND BusinessDate = '$business_date';")
  if [[ -z $row ]]; then
    echo "  ${RED}✗ The API answered HTTP $code, but no summary was saved.${RESET} See Application > View API logs."
    return
  fi
  IFS='|' read -r orders subtotal tax tip total period_start period_end <<< "$row"
  echo "  ${GREEN}✓ Summary for $business_date, location $location${RESET}"
  echo "    Orders $orders · Subtotal $(money "$subtotal") · Tax $(money "$tax") · Tips $(money "$tip") · Total $(money "$total")"
  echo "    ${DIM}Business day: $period_start to $period_end UTC${RESET}"
}

# Prints the last exception message the API logged after byte <offset> of its log, if any.
show_api_error_since() { # show_api_error_since <offset>
  [[ -f $LOG_FILE ]] || return 0
  local line
  line=$(tail -c "+$(( ${1:-0} + 1 ))" "$LOG_FILE" | no_cr \
    | grep -E '^[[:space:]]*[A-Za-z0-9_.]+Exception: ' | tail -1 | sed 's/^[[:space:]]*//')
  [[ -n $line ]] && echo "    ${DIM}${line:0:200}${RESET}"
  return 0
}

resend_last() {
  if [[ -z $LAST_BODY ]]; then
    echo "  ${RED}No webhook sent yet.${RESET}"
    return
  fi
  local event event_id
  event=$(sed -n 's/.*"event":"\([^"]*\)".*/\1/p' <<< "$LAST_BODY")
  event_id=$(sed -n 's/.*"event_id":"\([^"]*\)".*/\1/p' <<< "$LAST_BODY")

  echo
  echo "  ${BOLD}Resend last webhook${RESET}"
  echo "  Event:    $event"
  echo "  Event ID: $event_id"
  echo "  Target:   $TARGET_URL/webhooks/ssp"
  echo "  Body:     ${DIM}$LAST_BODY${RESET}"
  echo
  echo "  ${DIM}It keeps the same event_id, so the API should ignore it as a duplicate.${RESET}"
  if ! confirm "Resend it?"; then
    echo "  ${DIM}Cancelled.${RESET}"
    return
  fi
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

# Prints the URL the API is configured to listen on ("Urls" in appsettings.json).
configured_api_url() {
  local url
  url=$(sed -n 's/.*"Urls"[[:space:]]*:[[:space:]]*"\([^";]*\).*/\1/p' "$API_PROJECT/appsettings.json" 2> /dev/null | head -1)
  echo "${url:-http://localhost:5000}"
}

# Prints "<pid> <command>" of a process already listening on the port, if any.
# macOS AirPlay Receiver (ControlCenter) listens on *:5000, but the API can still
# bind localhost:5000 next to it, so it is not counted as a conflict.
port_owner() {
  if [[ $OS == windows ]]; then
    local pid name
    pid=$(netstat -ano 2> /dev/null | no_cr \
      | awk -v port=":$1" '$1 == "TCP" && $4 == "LISTENING" && substr($2, length($2) - length(port) + 1) == port { print $5; exit }')
    [[ -z $pid ]] && return
    name=$(tasklist //FI "PID eq $pid" //FO CSV //NH 2> /dev/null | no_cr | head -1 | cut -d, -f1 | tr -d '"')
    echo "$pid ${name:-unknown}"
    return
  fi
  lsof -nP -iTCP:"$1" -sTCP:LISTEN 2> /dev/null | awk 'NR > 1 && $1 != "ControlCe" { print $2, $1; exit }'
}

# Checks what the API needs before it starts. Returns non-zero to cancel the start.
api_preflight() {
  local missing file port owner
  missing=$(missing_secrets)
  if [[ -n $missing ]]; then
    echo "  ${RED}✗${RESET} Missing secrets:$missing"
    confirm "Set them up now?" && setup_secrets
    if [[ -n $(missing_secrets) ]]; then
      echo "  ${RED}Start cancelled: secrets are missing.${RESET}"
      return 1
    fi
  fi

  if file=$(db_path) && [[ ! -f $file ]]; then
    echo "  ${RED}✗${RESET} Database not found ${DIM}(${file#"$SRC_DIR"/})${RESET}"
    confirm "Set it up now?" && setup_database
    if [[ ! -f $file ]]; then
      echo "  ${RED}Start cancelled: there is no database.${RESET}"
      return 1
    fi
  fi

  port=$(configured_api_url)
  port=${port##*:}
  port=${port%%/*}
  owner=$(port_owner "$port")
  if [[ -n $owner ]]; then
    echo "  ${RED}✗${RESET} Port $port is already in use by ${owner#* } (pid ${owner%% *})."
    echo "    ${DIM}Another copy of the API may be running, for example from your IDE. Stop it, then start again.${RESET}"
    return 1
  fi
}

start_api() {
  if api_pid > /dev/null; then
    echo "  API is already running."
    return
  fi
  api_preflight || return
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
    url=$(no_cr < "$LOG_FILE" | sed -n 's/.*Now listening on: \(http[^ ]*\).*/\1/p' | head -1)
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
  echo "  ${DIM}API is still starting. Use Application > View API logs to follow it.${RESET}"
}

stop_api() {
  local pid
  if ! pid=$(api_pid); then
    echo "  API is not running."
    rm -f "$PID_FILE"
    return
  fi
  # dotnet run starts the app as a child process, so stop both.
  stop_process_tree "$pid" 10
  rm -f "$PID_FILE"
  echo "  ${GREEN}API stopped.${RESET}"
}

# Prints the HTTP URL the API last listened on, or the default.
api_url() {
  local url=""
  [[ -f $LOG_FILE ]] && url=$(no_cr < "$LOG_FILE" | sed -n 's/.*Now listening on: \(http:[^ ]*\).*/\1/p' | tail -1)
  echo "${url:-http://localhost:5000}"
}

view_logs() { # view_logs <file> <name>
  if [[ ! -f $1 ]]; then
    echo "  No logs for $2 yet. Start $2 first."
    return
  fi
  echo "  ${DIM}Following $1. Press Ctrl+C to return to the menu ($2 keeps running).${RESET}"
  trap ':' INT
  tail -n 100 -f "$1"
  trap - INT
}

# ---------- ngrok tunnel ----------

# Prints ngrok's PID if the console started it and it is running.
ngrok_pid() {
  [[ -f $NGROK_PID_FILE ]] || return 1
  local pid
  pid=$(< "$NGROK_PID_FILE")
  kill -0 "$pid" 2> /dev/null && echo "$pid"
}

ngrok_status() {
  local pid url
  url=$(ngrok_url)
  if pid=$(ngrok_pid); then echo "${GREEN}running${RESET} ${url:-${DIM}(no tunnel yet)${RESET}} ${DIM}(pid $pid)${RESET}"
  elif [[ -n $url ]]; then echo "${GREEN}running${RESET} $url ${DIM}(started outside the console)${RESET}"
  elif ! ngrok_installed; then echo "${RED}not installed${RESET}"
  elif ! ngrok_has_authtoken; then echo "${RED}no authtoken${RESET} ${DIM}(Config > Set up ngrok)${RESET}"
  else echo "${RED}stopped${RESET}"
  fi
}

start_ngrok() {
  if ! ngrok_installed; then
    echo "  ${RED}ngrok is not installed.${RESET} Install it from Config > Install tools."
    return
  fi
  if ngrok_pid > /dev/null; then
    echo "  ngrok is already running."
    return
  fi
  if [[ -n $(ngrok_url) ]]; then
    echo "  ${RED}An ngrok tunnel started outside the console is already running.${RESET} Stop it first with Application > Stop ngrok."
    return
  fi
  if ! ngrok_has_authtoken; then
    echo "  ${RED}ngrok has no authtoken.${RESET}"
    setup_ngrok
    ngrok_has_authtoken || return
  fi
  mkdir -p "$RUN_DIR"

  local upstream reserved
  upstream=$(api_url)
  local args=(http "$upstream" --log=stdout --log-format=logfmt)
  reserved=$(ngrok_reserved_url)
  [[ -n $reserved ]] && args+=(--url "$reserved")

  # Runs detached from the terminal, so quitting the dev console leaves the tunnel running.
  nohup ngrok "${args[@]}" > "$NGROK_LOG_FILE" 2>&1 < /dev/null &
  echo $! > "$NGROK_PID_FILE"

  echo "  Starting ngrok -> $upstream..."
  api_pid > /dev/null || echo "  ${DIM}The API is not running; requests through the tunnel fail until you start it.${RESET}"
  local url
  for _ in $(seq 1 15); do
    url=$(ngrok_url)
    if [[ -n $url ]]; then
      echo "  ${GREEN}ngrok running on $url${RESET} ${DIM}(logs: $NGROK_LOG_FILE)${RESET}"
      echo "  Webhook URL for SSP: ${BOLD}$url/webhooks/ssp${RESET}"
      return
    fi
    if ! ngrok_pid > /dev/null; then
      echo "  ${RED}ngrok exited during startup. Last log lines:${RESET}"
      tail -n 10 "$NGROK_LOG_FILE"
      rm -f "$NGROK_PID_FILE"
      return
    fi
    sleep 1
  done
  echo "  ${DIM}ngrok is still starting. Use Application > View ngrok logs to follow it.${RESET}"
}

stop_ngrok() {
  local pid url reply external=""
  url=$(ngrok_url)
  if ! pid=$(ngrok_pid); then
    external=native
    rm -f "$NGROK_PID_FILE"
    if [[ -z $url ]]; then
      echo "  ngrok is not running."
      return
    fi
    if [[ $OS == windows ]]; then
      pid=$(tasklist //FI "IMAGENAME eq ngrok.exe" //FO CSV //NH 2> /dev/null | no_cr | grep -i '^"ngrok' | head -1 | cut -d, -f2 | tr -d '"')
    else
      pid=$(pgrep -x ngrok | head -1)
    fi
    if [[ -z $pid ]]; then
      echo "  ${RED}A tunnel is up on 127.0.0.1:4040, but no ngrok process was found to stop.${RESET}"
      return
    fi
    read -r -p "  ngrok was started outside the console (pid $pid). Stop it anyway? [y/N] " reply
    [[ $reply == [yY]* ]] || return
  fi

  stop_process_tree "$pid" 5 "$external"
  rm -f "$NGROK_PID_FILE"
  # Don't leave the webhook tester pointing at a tunnel that no longer exists.
  [[ -n $url && $TARGET_URL == "$url" ]] && TARGET_URL=$(api_url)
  echo "  ${GREEN}ngrok stopped.${RESET}"
}

# ---------- everything ----------

start_everything() {
  echo
  echo "  ${BOLD}Start everything${RESET}"
  if api_pid > /dev/null; then
    echo "  API is already running."
  else
    start_api
    api_pid > /dev/null || return
  fi

  if [[ -n $(ngrok_url) ]]; then
    echo "  ngrok is already running."
  elif ngrok_installed && ngrok_has_authtoken; then
    start_ngrok
  else
    echo "  ${DIM}Skipping ngrok: it is not set up (Config > Set up ngrok).${RESET}"
  fi

  local url
  url=$(ngrok_url)
  echo
  echo "  ${BOLD}Ready${RESET}"
  echo "  API:         $(api_url)"
  if [[ -n $url ]]; then
    echo "  Public URL:  $url"
    echo "  SSP webhook: ${BOLD}$url/webhooks/ssp${RESET}"
    if printf '%s' "$url/webhooks/ssp" | copy_to_clipboard 2> /dev/null; then
      echo "  ${DIM}The SSP webhook URL is copied to the clipboard.${RESET}"
    fi
  fi
}

stop_everything() {
  echo
  echo "  ${BOLD}Stop everything${RESET}"
  stop_api
  if ngrok_pid > /dev/null; then
    stop_ngrok
  elif [[ -n $(ngrok_url) ]]; then
    echo "  ${DIM}ngrok was started outside the console, so it is left running (Application > Stop ngrok).${RESET}"
  else
    echo "  ngrok is not running."
  fi
}

quit() {
  local running="" reply
  api_pid > /dev/null && running="The API"
  ngrok_pid > /dev/null && running+="${running:+ and }ngrok"
  if [[ -n $running ]]; then
    read -r -p "  $running still running. Stop before quitting? [y/N] " reply
    [[ $reply == [yY]* ]] && stop_everything
  fi
  exit 0
}

# ---------- menu ----------

secrets_status() {
  echo "Ssp:Webhook $(mask "$WEBHOOK_SECRET")  Ssp:ApiKey $(mask "$API_KEY")  ConnectionStrings:Default $(mask "$CONNECTION_STRING")"
}

config_page() {
  local choice
  while true; do
    echo
    echo "  ${BOLD}Config${RESET}"
    echo "  Tools:    $(tools_status)"
    echo "  Secrets:  $(secrets_status)"
    echo "  Database: $(db_status)"
    echo "  ngrok:    $(ngrok_status)"
    echo
    echo "  1) Install tools"
    echo "  2) Set up secrets"
    echo "  3) Set up database"
    echo "  4) Set up ngrok"
    echo "  5) Rebuild database  ${DIM}deletes all data${RESET}"
    echo "  b) Back"
    read -r -p "  > " choice || exit 0
    case $choice in
      1) install_tools ;;
      2) setup_secrets ;;
      3) setup_database ;;
      4) setup_ngrok ;;
      5) rebuild_database ;;
      b|B) return ;;
      *) echo "  ${RED}Unknown option.${RESET}" ;;
    esac
  done
}

test_page() {
  local choice
  while true; do
    echo
    echo "  ${BOLD}Test${RESET}"
    echo "  API:    $(api_status)"
    echo "  Target: $TARGET_URL"
    echo
    echo "  1) Send installation.created"
    echo "  2) Send installation.removed"
    echo "  3) Send end-of-day summary"
    echo "  4) Resend last webhook"
    echo "  5) Recent webhook events"
    echo "  6) Recent end-of-day summaries"
    echo "  7) Set target URL"
    echo "  b) Back"
    read -r -p "  > " choice || exit 0
    case $choice in
      1) send_installation_created; pause ;;
      2) send_installation_removed; pause ;;
      3) send_end_of_day_summary; pause ;;
      4) resend_last; pause ;;
      5) recent_webhook_events; pause ;;
      6) recent_summaries; pause ;;
      7) set_target ;;
      b|B) return ;;
      *) echo "  ${RED}Unknown option.${RESET}" ;;
    esac
  done
}

application_page() {
  local choice
  while true; do
    echo
    echo "  ${BOLD}Application${RESET}"
    echo "  API:   $(api_status)"
    echo "  ngrok: $(ngrok_status)"
    echo
    echo "  1) Start API (background)"
    echo "  2) Stop API"
    echo "  3) View API logs"
    echo "  4) Start ngrok (background)"
    echo "  5) Stop ngrok"
    echo "  6) View ngrok logs"
    echo "  b) Back"
    read -r -p "  > " choice || exit 0
    case $choice in
      1) start_api ;;
      2) stop_api ;;
      3) view_logs "$LOG_FILE" "the API" ;;
      4) start_ngrok ;;
      5) stop_ngrok ;;
      6) view_logs "$NGROK_LOG_FILE" "ngrok" ;;
      b|B) return ;;
      *) echo "  ${RED}Unknown option.${RESET}" ;;
    esac
  done
}

print_status() {
  echo "  API:      $(api_status)"
  echo "  ngrok:    $(ngrok_status)"
  echo "  Secrets:  $(secrets_status)"
  echo "  Database: $(db_status)"
}

main_menu() {
  echo
  echo "  ${BOLD}SSPPOS Task-D dev console${RESET}"
  print_status
  echo
  echo "  1) Start everything  ${DIM}checks, API, ngrok, copies the SSP webhook URL${RESET}"
  echo "  2) Stop everything"
  echo "  3) Config           ${DIM}tools, secrets, database, ngrok${RESET}"
  echo "  4) Test             ${DIM}send webhooks and end-of-day summaries, see the results${RESET}"
  echo "  5) Application      ${DIM}start/stop the API and ngrok separately, logs${RESET}"
  echo "  q) Quit"
}

usage() {
  cat << EOF
Usage: Task-D/_scripts/dev-console.sh [command]

With no command, opens the menu.

Commands:
  start       Start the API and ngrok
  stop        Stop the API and ngrok
  status      Show the API, ngrok, secrets, database and tools
  events      List recent webhook events
  summaries   List recent end-of-day summaries
  help        Show this help
EOF
}

load_secrets
load_ids

if (( $# )); then
  case $1 in
    start) start_everything ;;
    stop) stop_everything ;;
    status) echo; print_status; echo "  Tools:    $(tools_status)" ;;
    events) recent_webhook_events ;;
    summaries) recent_summaries ;;
    help | -h | --help) usage ;;
    *) echo "Unknown command: $1" >&2; echo >&2; usage >&2; exit 2 ;;
  esac
  exit
fi

startup_checks
while true; do
  main_menu
  read -r -p "  > " choice || exit 0
  case $choice in
    1) start_everything ;;
    2) stop_everything ;;
    3) config_page ;;
    4) test_page ;;
    5) application_page ;;
    q|Q) quit ;;
    *) echo "  ${RED}Unknown option.${RESET}" ;;
  esac
done
