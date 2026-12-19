# SSP POS: End-of-day summary

An SSP POS plugin that records each location's paid orders for the business day: order count, subtotal, tax, tips and total.

## How it works

1. SSP sends an `installation.created` webhook. The plugin saves the installation and its location's time zone.
2. A summary is generated with `POST /testing/end-of-day-summaries`. The plugin fetches the day's paid orders from SSP and saves the totals.

## Endpoints

### This API

| Endpoint | Purpose |
|---|---|
| `POST /webhooks/ssp` | Receives SSP webhooks (`installation.created`, `installation.removed`). Requires a valid `X-SSP-Signature` header. |
| `POST /testing/end-of-day-summaries` | Generates a summary. Body: `{"installationId": 16, "locationId": 1000000012, "businessDate": "2026-12-16"}` |
| `GET /health` | Returns 200 when the API is up. |

### SSP POS API

Base URL `https://api.ssppos.com/api/plugin/v1/`, authenticated with the `X-Plugin-Api-Key` header.

| Endpoint | Used for |
|---|---|
| `GET /locations/{id}` | Fetching the location's time zone when it's installed |
| `GET /orders?location_id={id}&status=PAID&limit=100&since={date}` | Fetching the day's paid orders, a page at a time |
| `GET /installation` | In the client, but not called yet |

## Database

```mermaid
erDiagram
    Locations ||--o{ Installations : "has"
    Locations ||--o{ EndOfDaySummaries : "has"
    Installations ||--o{ EndOfDaySummaries : "has"

    Locations {
        int LocationId PK
        int OrganizationId
        string TimeZone
        time DayEndCutoffLocal
    }
    Installations {
        int InstallationId PK
        int LocationId FK
        int OrganizationId
        string Status "Active or Removed"
        bool IsTrial
    }
    EndOfDaySummaries {
        int Id PK
        int InstallationId FK
        int LocationId FK
        date BusinessDate
        int OrderCount
        decimal Subtotal
        decimal Tax
        decimal Tip
        decimal Total
    }
    WebhookDeliveries {
        long Id PK
        string EventId
        int Sequence
        int EventType
        int InstallationId
        int Status "Processing, Processed or Failed"
    }
```

- A location can have many installations over time, but only one **Active** one.
- There's one summary per installation per business date. Generating it again replaces it.
- `WebhookDeliveries` isn't linked to the other tables. Each status change adds a new row for the same `EventId`, so it doubles as a history.

## Setup with the dev console

[`_scripts/dev-console.sh`](_scripts/dev-console.sh) is a menu that sets up, runs and tests the app.

### Before you start

The console runs on macOS, Linux and Windows. On Windows, run it from **Git Bash** (installed with [Git for Windows](https://git-scm.com/download/win)) or WSL, not PowerShell or Command Prompt.

The console installs the tools it needs: `dotnet-ef`, `sqlite3`, and optionally ngrok. It uses Homebrew on macOS and winget on Windows. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) yourself on macOS and Linux; on Windows the console can install it.

From SSP, get:

- The **webhook signing secret**, saved as `Ssp:Webhook`
- The **plugin API key**, saved as `Ssp:ApiKey`

### 1. Open the console

From the repo root, in a terminal (Git Bash on Windows):

```
Task-D/_scripts/dev-console.sh
```

On Windows, after the console installs a tool with winget, reopen Git Bash so the tool is on your PATH.

It checks your tools, secrets, database and ngrok first. For anything missing it offers to install or set it up. Press Enter to accept, then go to step 3.

### 2. Configure (option 3, Config)

1. **Install tools:** installs any missing tools, and asks before installing ngrok.
2. **Set up secrets:** enter the webhook secret and API key, which aren't shown as you type. Press Enter to keep the default connection string, `Data Source=sspquickbooks.db`.
3. **Set up database:** creates the SQLite database in `SSPPOS-Task-D.Api/`.
4. **Set up ngrok** (optional): paste your ngrok authtoken, and a reserved URL if you have one.
5. **Rebuild database:** deletes the database and creates it again from the migrations. Use it after a schema change or to start from empty. It asks before deleting anything, and stops the API first if it's running.

### 3. Start everything (option 1)

Starts the API on `http://localhost:5000` and, if it's set up, ngrok. When ngrok is running, the console shows the public webhook URL (`<ngrok URL>/webhooks/ssp`) and copies it to the clipboard. Paste it into SSP as the plugin's webhook URL.

### 4. Test (option 4)

1. **Send installation.created:** saves an installation and its location. This calls the real SSP API, so it needs a valid API key and location ID.
2. **Send end-of-day summary:** enter the installation ID, location ID and business date. The console shows the order count and totals once the summary is built.
3. **Recent webhook events** and **Recent end-of-day summaries:** list the latest of each.

The console remembers the IDs you last entered and offers them as defaults.

### When you're done

Choose **Stop everything** (option 2), or **q** to quit. The console offers to stop anything still running.

### Without the menu

```
Task-D/_scripts/dev-console.sh start      # start the API and ngrok
Task-D/_scripts/dev-console.sh stop       # stop them
Task-D/_scripts/dev-console.sh status     # API, ngrok, secrets, database and tools
Task-D/_scripts/dev-console.sh events     # recent webhook events
Task-D/_scripts/dev-console.sh summaries  # recent end-of-day summaries
```
