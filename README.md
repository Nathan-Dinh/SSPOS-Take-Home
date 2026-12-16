# SSP POS + QuickBooks Online Integration

**A restaurant accounting integration that automatically synchronizes sales, payments, refunds, and tax information from SSP POS into QuickBooks Online.**

The goal is to eliminate manual bookkeeping and help restaurant owners keep their financial records up to date without entering transactions twice.


---
# Configuration

## Envoirment
```
dotnet user-secrets set "Ssp:ApiKey" "<API_KEY>" --project Task-D/SSPPOS-Task-D.Api
dotnet user-secrets set "Ssp:Webhook" "<API_KEY>" --project Task-D/SSPPOS-Task-D.Api
dotnet user-secrets set "ConnectionStrings:Default" "Data Source=sspquickbooks.db" --project SSPPOS-Task-D.Api
```

```
dotnet user-secrets list   --project SSPPOS-Task-D.Api        # show all
dotnet user-secrets remove "Ssp:Webhook" --project Task-D/SSPPOS-Task-D.Api
dotnet user-secrets remove "Ssp:ApiKey" --project Task-D/SSPPOS-Task-D.Api
dotnet user-secrets remove "<KEY>" --project SSPPOS-Task-D.Api
dotnet user-secrets clear  --project SSPPOS-Task-D.Api        # remove all
```

---
# Plugin Features

## In Scope
### Event-Driven QuickBooks Synchronization

- **Order synchronization:** Automatically create corresponding sales receipts in QuickBooks when an order is successfully paid in SSP.
- **Payment synchronization:** Capture payment information, including payment method, transaction amount, and payment status.
- **Order cancellation handling:** Identify cancelled orders and ensure they are not incorrectly recorded as completed sales.
- **Tax synchronization:** Map SSP tax information to the appropriate QuickBooks tax codes.
- **Daily sales synchronization:** Optionally consolidate daily sales information into accounting summaries to reduce the number of individual records created in QuickBooks.

## Logging and Audit History

- **Event logging:** Record incoming SSP webhook events, including event type, event ID, timestamp, and processing status.
- **Synchronization history:** Maintain a record of each transaction synchronized with QuickBooks, including its SSP transaction reference and corresponding QuickBooks record ID.
- **Error logging:** Capture API errors, authentication failures, validation issues, and unsuccessful synchronization attempts.
- **Retry history:** Track automatic retry attempts and their outcomes.
- **Audit trail:** Record important integration activities, including initial setup, account mapping changes, connection changes, and manual synchronization attempts.

## **Synchronization Monitoring and Error Recovery**

- **Automatic retries:** Retry failed QuickBooks requests when failures are temporary, such as network interruptions or API service outages.
- **Duplicate prevention:** Use SSP event IDs and transaction references to prevent duplicate records when webhooks are delivered more than once.
- **Failed transaction tracking:** Maintain a queue of transactions that could not be synchronized successfully.
- **Manual retry:** Allow administrators to retry failed synchronization attempts after resolving the underlying issue.
- **Connection monitoring:** Detect expired QuickBooks authorization, revoked permissions, and disconnected accounts.
- **Synchronization status:** Track transactions as pending, processing, synchronized, or failed.

## QuickBooks Account Configuration

- **QuickBooks connection:** Authenticate and connect an existing QuickBooks Online company using OAuth 2.0.
- **Account mapping:** Map SSP payment methods and transaction types to the appropriate QuickBooks accounts.
- **Tax mapping:** Associate SSP tax rates with corresponding QuickBooks tax codes.
- **Location mapping:** Configure how SSP restaurant locations map to QuickBooks classes, locations, or other accounting dimensions supported by the connected company.
- **Synchronization preferences:** Configure which supported SSP events trigger synchronization.
- **Initial synchronization:** Support an optional historical import of eligible transactions, with safeguards against importing duplicates.

## Data Validation and Reconciliation

- **Transaction validation:** Verify that required order, payment, and tax information is present before creating accounting records.
- **Amount verification:** Ensure that transaction totals, discounts, taxes, tips, and refunds are represented correctly.
- **Record matching:** Maintain references between SSP transactions and QuickBooks accounting records.
- **Reconciliation checks:** Identify discrepancies between SSP transaction totals and the corresponding QuickBooks records.
- **Missing record detection:** Identify transactions that were received by the plugin but were not successfully recorded in QuickBooks.
- **Daily reconciliation:** Provide a summary of synchronized and unsynchronized transactions for a selected business day.

## Out of Scope

- **Location-based synchronization:** Associate transactions with the correct QuickBooks accounts or classes based on the originating SSP location.
- **Refund synchronization:** Detect refunds in SSP and create corresponding refund records in QuickBooks, referencing the original transaction where possible.
- **Filtering and search:** Allow administrators to review synchronization history by date, event type, transaction ID, location, or status.