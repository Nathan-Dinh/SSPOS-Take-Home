## LLR: Unavailable items on the order status page

### What this builds on

These are assumptions about SSP today, based on how 86ing is described:

- A menu item has an availability flag that staff set when they 86 it, and SSP pushes that change to every ordering screen right away.
- An order item stays **Pending** until a waiter approves it, and is then sent to the kitchen.
- Waiters can already override an 86'd item when approving an order.

### Data

An item counts as **unavailable** when all three are true:

```
orderItem.status == Pending
  AND menuItem.is86d
  AND NOT orderItem.override
```

This is worked out from existing data, not stored as a new status. If the kitchen un-86s the dish, the item moves back to **Pending items** on its own, with nothing to clean up.

New fields on an order item:

| Field | Type | Purpose |
|---|---|---|
| `override` | bool, default `false` | The **Override** tag. Set when a waiter overrides the item. |
| `overriddenBy`, `overriddenAt` | waiter ID, timestamp | Who overrode it and when |
| `inquiryRequestedAt` | timestamp, nullable | Set when the guest taps **Inquiry**, so the button shows "Waiter notified" |
| `replacesItemId` | order item ID, nullable | Set on a replacement, pointing at the 86'd item it replaced. Used for metrics. |

### Components

**Guest: order status page**

| Component | Change |
|---|---|
| **Unavailable** section | New. Lists unavailable items and hides itself when there are none. |
| Unavailable item card | New. Shows the item with a "Sold out" label and **Replace** / **Inquiry** buttons. After **Inquiry**, it shows "Waiter notified" and disables both buttons. |
| **Pending items** section | Leaves out unavailable items. Shows the **Override** tag on overridden items. |
| Menu | When opened from **Replace**, it carries the ID of the item being replaced. |

**Waiter: approval screen**

| Component | Change |
|---|---|
| Inquiry request | New. Appears in the waiter's queue, e.g. "Table 12 asks about Salmon (86'd)", with an **Override** button. |
| Pending item row | Shows the **Override** tag. |

**API**

| Endpoint | Who | What it does |
|---|---|---|
| `POST /orders/{id}/items` with `replacesItemId` | Guest | Adds the replacement as **Pending** and removes the 86'd item, in one transaction |
| `POST /orders/{id}/items/{itemId}/inquiry` | Guest | Sets `inquiryRequestedAt` and creates the waiter's inquiry request |
| `POST /orders/{id}/items/{itemId}/override` | Waiter | Sets `override`, `overriddenBy` and `overriddenAt`, and closes the inquiry |

### Flow

```mermaid
stateDiagram-v2
    [*] --> Pending: guest adds item
    Pending --> Unavailable: staff 86 the dish
    Unavailable --> Pending: dish un-86'd
    Unavailable --> Removed: Replace (new item added as Pending)
    Unavailable --> Inquiry: Inquiry
    Inquiry --> Pending: waiter overrides (Override tag)
    Pending --> Sent: waiter approves
    Sent --> [*]
```

1. Staff 86 a dish. SSP's existing push reaches the order status page, and any pending item for that dish moves to **Unavailable**.
2. **Replace:** the guest picks a new item from the menu. The server adds it as **Pending** and removes the 86'd item together, so the guest never ends up with both or neither.
3. **Inquiry:** the waiter sees the request and overrides the item. It goes back to **Pending items** with the **Override** tag.
4. The guest sends the order, and the waiter approves the pending items as they do today.

### How it fits what exists

- **Unchanged:** how staff 86 a dish, the live push to ordering screens, the menu, waiter approval, and the waiter override itself.
- **New:** the **Unavailable** section, the **Replace** and **Inquiry** buttons, the inquiry request on the waiter's screen, and four order-item fields.

### Open questions

- **Can the guest send the rest of the order while an item is unavailable?** This design assumes yes, and the unavailable item isn't sent.
- **What if the waiter won't override?** One option is a **Decline** button that clears the inquiry and leaves only **Replace**.
- **What if the guest never acts?** Should the waiter see unresolved unavailable items at approval time, the way they do today?
