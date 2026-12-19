# HLR: Let guests resolve an 86'd item in their pending order

## Current flow

```mermaid
flowchart LR
    A(["Guest orders from the online menu"]) --> B["Guest submits the order and gets an order code"]
    B --> C["Guest enters the code on the Splt website"]
    C --> H["Homepage: pay, order more items, or track order status"]
    H -->|"Track order status"| O["Order status page lists the items and shows which are pending"]
    O --> S["Guest notifies waiter"]
    S --> W["Waiter approves the pending items"]
    W --> K(["Guest sends the order to the kitchen"])
```

## Problem

When an item in **Pending items** on Splt's order status page is 86'd, the guest isn't told, so they carry on as if it's still available. When they try to change its quantity or notify the waiter, they're hit with an error, with no indication of which item is affected or what went wrong. The order is stuck until a waiter overrides the item while approving it. This confuses the guest and leaves them feeling they did something wrong, when it's something they could fix themselves.

## What we'll build

- **HLR-1:** An 86'd item moves to a new **Conflict** section, and the guest is notified.
- **HLR-2:** Each item in **Conflict** has two buttons: **Replace** and **Inquiry**.
- **HLR-3:** **Replace** lets the guest swap the item for another from the menu. The new item goes to **Pending items**.
- **HLR-4:** **Inquiry** asks the waiter to override the item, for when the kitchen can still make it. If the waiter agrees, the item goes back to **Pending items** with an **Override** tag. If they decline, it stays in **Conflict** and the guest is told, so they can choose **Replace** instead.

```mermaid
flowchart LR
    A(["Guest orders from the online menu"]) --> B["Guest submits the order and gets an order code"]
    B --> E["Guest enters the code on the Splt website"]
    E --> H["Homepage: pay, order more items, or track order status"]
    H -->|"Track order status"| P["Order status page lists the items and shows which are pending"]
    P --> Q{"Is a pending item 86'd?"}
    Q -->|"No"| S["Guest notifies waiter"]
    Q -->|"Yes"| C["Item moves to Conflict and guest is notified (HLR-1)"]
    C --> D{"Replace or Inquiry? (HLR-2)"}
    D -->|"Replace"| R["Guest picks a new item from the menu (HLR-3)"]
    D -->|"Inquiry"| O["Waiter overrides the item and tags it Override (HLR-4)"]
    R --> N["Item returns to Pending items"]
    O --> N
    N --> S
    S --> W["Waiter approves"]
    W --> K(["Guest sends the order to the kitchen"])

    classDef new fill:#e6f4ea,stroke:#2e7d32,color:#000
    class C,D,R,O,N new
```

> Green steps are new. The rest is the existing order flow, so replaced and overridden items still need waiter approval before they reach the kitchen.

## Who it's for

- **Guests:** they're told as soon as an item is 86'd, and they decide what to do about it.
- **The restaurant:** a guest who replaces an 86'd item keeps ordering, so the sale isn't lost.
- **Waiters:** they override an item only when a guest asks, and they still approve every replacement and override.

## Why this one first

1. **It's the only case the guest can't resolve.** On the web menu, the guest is warned before the order is placed: the item shows as sold out, or checkout is blocked. On Splt, the order is already placed, the guest isn't told, and they depend on a waiter to override the item.
2. **It's a second chance to order.** Going back to the menu, with what's already on the table in mind, can lead to a better choice or an extra item instead of a lost one.
3. **It's small.** It reuses the menu, the pending-approval flow and the waiter override. The only new data is the **Override** tag.

## How we'll know it worked

- Fewer guests see an error on the order status page because of an 86'd item
- Fewer orders wait on a waiter to override an 86'd item
- More 86'd items are replaced instead of dropped
- Orders with an 86'd item stay about as large as orders without one