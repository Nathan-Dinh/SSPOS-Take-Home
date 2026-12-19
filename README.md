# SSPPOS take-home

How to find your way around this repo.

```
.
├── _slides.md            Presentation (Marp)
├── _what-i-noticed.md    Part 1: what I noticed using SSPPOS
├── _ai-usage.md          How I used AI
├── _assets/              Diagrams and mockups used by the slides
├── Task-A/               Track A: 86'd items in a pending order
└── Task-D/               Track D: end-of-day sales summary plugin
```

## Task A

| File | What it is |
|---|---|
| [README.md](Task-A/README.md) | The brief |
| [SSPPOS-Menu.html](Task-A/SSPPOS-Menu.html) | A page that loads the SSPPOS online menu |
| [Submission/Current-State.md](Task-A/Submission/Current-State.md) | How it works today |
| [Submission/HLR/1-HLR.md](Task-A/Submission/HLR/1-HLR.md) | High-level requirements |
| [Submission/LLR/1-LLR.md](Task-A/Submission/LLR/1-LLR.md) | Low-level requirements |

## Task D

| Path | What it is |
|---|---|
| [README.MD](Task-D/README.MD) | Setup, how to run it, features |
| [_scripts/dev-console.sh](Task-D/_scripts/dev-console.sh) | Dev console: config, start, test |
| [docs/ADR/](Task-D/docs/ADR/) | Architecture decisions |
| `SSPPOS-Task-D.slnx` | The .NET solution |
| `SSPPOS-Task-D.Api/` | Entry point and background workers |
| `SSPPOS-Task-D.Presentation/` | Controllers and webhook signature check |
| `SSPPOS-Task-D.Application/` | Use cases and event handling |
| `SSPPOS-Task-D.Domain/` | Entities and business-day rules |
| `SSPPOS-Task-D.Infrastructure/` | Database, SSPPOS API client |
