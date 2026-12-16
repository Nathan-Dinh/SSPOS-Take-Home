# The situation: 

When a restaurant runs out of a dish mid-service, staff "86" it in SSP and it disappears from every **ordering screen** at once. 

## Read how this works today: 

How SSP fits together → When something runs out, plus the kitchen and menu pages it links to.

### Current State:

#### User Menu

**1. The item is 86'd before the user opens the menu**

*How it's handled today:* The item is crossed out and grayed, with a "Sold out" tag.

**2. The item is 86'd while the user is browsing, before they add it to the cart**

*How it's handled today:* The checkout button is grayed out and can't be clicked.

**3. The item is 86'd while it's in the user's cart, before checkout**

*How it's handled today:* When the user tries to submit the order, an error message appears above the checkout button and the order can't be placed.

**4. The item is 86'd after the order has been made**

*How it's handled today:* The user isn't told the item is unavailable, and a waiter has to override it when approving the order.

**5. The item is 86'd after the order has been made**
*How it's handled today:* 

---

# Your task: 

Pick one gap or improvement you think matters most, and design the next step.

## HLR: Let guests resolve an 86'd item in their pending order

### Problem

On Splt's order status page, items waiting for waiter approval sit in **Pending items**. When one of them is 86'd:

- **The guest isn't told.** They only find out when they change the item's quantity or send the order.
- **The guest can't fix it.** A waiter overrides the item at approval, without the guest's input.
- **The restaurant risks the sale.** A confused guest may drop the item without replacing it, or give up on the order.

### What we'll build

| # | Requirement |
|---|---|
| HLR-1 | As soon as an item is 86'd, it moves from **Pending items** to a new **Unavailable** section. |
| HLR-2 | Each unavailable item has two buttons: **Replace** and **Inquiry**. |
| HLR-3 | **Replace** opens the menu. The new item goes to **Pending items** and the 86'd item is removed. |
| HLR-4 | **Inquiry** asks the waiter to override the item. An overridden item goes back to **Pending items** with a new **Override** tag. |
| HLR-5 | Replacement and overridden items need waiter approval before they reach the kitchen, like any pending item. |

### Who it's for

- **Guests:** they know right away, and they choose what happens next.
- **The restaurant:** guests who go back to the menu keep ordering, so a sold-out dish isn't a lost sale.
- **Waiters:** they override only when asked, and still approve every change.

### Why this one first

1. **It's the only case the guest can't resolve.** In cases 1–3 the guest is warned before they commit. In case 4 they've already committed, aren't told, and depend on a waiter.
2. **It's a second chance to order.** Going back to the menu, with what's already on the table in mind, can lead to a better choice or an extra item instead of a lost one.
3. **It's small.** It reuses the menu, the pending-approval flow and the waiter override. The only new data is the **Override** tag.

### How we'll know it worked

- More 86'd items are replaced instead of dropped
- Fewer orders are abandoned after an item is 86'd
- Orders with an 86'd item stay about as large as orders without one
- Fewer waiter overrides for 86'd items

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

---

## What to bring:

- A short HLR (high-level requirements): what you'd build, for whom, and why this one first.

- A short LLR (low-level requirements): data, components, flow, and how it fits what exists.

- The edge cases you'd worry about.

### A test plan: 

how you'd know it works.

### Optional: 

a small prototype or code sketch, if it helps you explain. At SSP, features start with an HLR and LLR that are reviewed before anyone writes code.

We're interested in how you think before you build.