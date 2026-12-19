# What I noticed using SSPPOS

## What worked well

- **It does a lot already.** SSPPOS has a kitchen screen (SSP Kitchen), a waiter app (SSP Waiter) and an admin dashboard (SSP Manager), and the common restaurant workflows are covered.
- **It gets better with use.** Once I understood the intended workflows, the experience improved a lot.

## What confused me

- **How the features connect.** I kept going back to earlier pages, because the feature I was on needed something set up somewhere else first. The menu was the clearest case. Items only appear online once they have both a menu and a category, and nothing told me that, so I spent about an hour and a half finding out why mine were missing. I also created a customization without knowing what its selection rule meant or how to set it.

```mermaid
flowchart LR
    A(["User makes a menu"]) --> B["User adds an item"]
    B --> C["User forgets to add a category"]
    C --> D["User goes back to the web menu and publishes"]
    D --> E{"Does the item show up?"}
    E -->|"No"| F["User is confused: they expected the item to be there"]

    classDef pain fill:#fde8e8,stroke:#c0392b,color:#000
    class C,F pain
```

```mermaid
flowchart LR
    A(["User clicks Customization"]) --> B["User adds a customization"]
    B --> C{"Does the customization show up?"}
    C -->|"Yes"| D(["Done"])
    C -->|"No"| E["User is confused"]

    classDef pain fill:#fde8e8,stroke:#c0392b,color:#000
    class E pain
```

## What owners and servers might think

- **"What do I set up next?"** Owners and servers who don't often use dashboards need setup to guide them step by step, so they don't misconfigure things along the way. For example, SSPPOS could warn that an item has no category and won't show on the online menu.
- **"This doesn't work. Why are we using it?"** When a workflow breaks, an owner or server won't see a setting they missed. They'll see a system that gets in their way, get frustrated, and may stop using SSPPOS altogether.

## Bottom line

On paper, SSPPOS is fantastic software for restaurants to deploy. But today there are too many gaps between its workflows for a user to find their way around it without a developer's help. Guided setup and clear warnings would close most of that gap.
