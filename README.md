# SSP POS take-home

## Task A: 86'd items in a pending order

A design for when an item is 86'd after the guest has placed their order on Splt. The guest isn't told today, so the item moves into a new **Conflict** section where they can **Replace** it or ask the waiter to override it.

- [Brief](Task-A/README.md)
- [Current state](Task-A/Submission/Current-State.md)
- [HLR](Task-A/Submission/HLR/1-HLR.md)
- [LLR](Task-A/Submission/LLR/1-LLR.md)

## Task D: End-of-day summary

An ASP.NET Core service that builds an end-of-day sales summary for each SSP location. For each business day it pulls the paid orders and records the order count, subtotal, tax, tips and total.

- [Setup and features](Task-D/README.MD)
- [Why ASP.NET Core (ADR-001)](docs/ADR/ADR-001:Backend.md)
