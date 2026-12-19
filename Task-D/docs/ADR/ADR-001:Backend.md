# ADR-001: Backend Framework Selection

- **Status:** Accepted
- **Date:** 2026-12-07
- **Decision:** Use ASP.NET Core (.NET) as the backend framework.

## Context

Determine which backend framework should be used to develop the SSP POS + QuickBooks integration plugin.
The backend needs to handle multiple concurrent webhook requests, communicate with external APIs, process synchronization events, and maintain reliable background operations.
The two frameworks considered were ASP.NET Core and Express.js.

## Decision

I decided to use ASP.NET Core with C# for the backend.
.NET has a mature ecosystem with strong long-term support, regular updates, and a wide range of built-in libraries and development tools.
It also provides the performance and scalability needed to handle concurrent requests and asynchronous processing. Its built-in support for dependency injection, configuration, logging, and background services makes it a good fit for this integration.

## Technology Choices

- **ASP.NET Core (.NET)** — Selected backend framework.
- **Express.js (Node.js)** — Alternative considered.

## Constraints

- **Development time:** The framework should allow rapid implementation without introducing unnecessary complexity.
- **Concurrency:** The backend must handle multiple incoming webhook requests and external API calls concurrently.
- **Reliability:** Synchronization workflows must support retries, error handling, and background processing.
- **Maintainability:** The implementation should be easy to extend and maintain as additional integrations are introduced.

## Consequences

**Positive**
- Access to a mature ecosystem and extensive development tooling.
- Strong support for asynchronous programming and concurrent operations.
- Built-in dependency injection, configuration, and logging.
- Background processing can be implemented using hosted services.
- Provides a foundation for future accounting integrations.

**Negative**
- Requires familiarity with the .NET ecosystem and its conventions.
- May introduce more initial project structure than a minimal Express application.
- External API availability and rate limits remain outside the application's control.

## Future Considerations

- Evaluate background job processing libraries if synchronization volume increases.
- Introduce additional accounting platform integrations.
- Evaluate scaling and deployment requirements as installation volume grows.