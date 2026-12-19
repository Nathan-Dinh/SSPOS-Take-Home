## LLR: Unavailable items on the order status page

## Current state

### Flow

```mermaid
sequenceDiagram
    participant G as Guest page (Splt)
    participant S as SSP API
    G->>S: GET order.getOrder, order.getGuestLock,<br/>menu.getSafetyDefinitions, allergy.getOrderAllergies
    S-->>G: Order, each item with is_available
    Note over G: 86'd items not flagged
    G->>S: POST menu.submitGuestOrder
    S-->>G: Generic error if an item is 86'd
    G->>S: GET order.getRounds
    S-->>G: The order's rounds
```

### Endpoints

SSP uses tRPC (`/api/trpc/<router>.<procedure>`). The four page-load calls are batched into one request.

| When | Endpoint | What it does | Relevant to 86 |
|---|---|---|---|
| Page load | GET `order.getOrder` | The order and its items, each with `is_available` | **Yes** |
| Page load | GET `order.getGuestLock` | Probably stops two guests editing at once (by its name) | Indirectly |
| Page load | GET `menu.getSafetyDefinitions` | Allergen and dietary definitions | No |
| Page load | GET `allergy.getOrderAllergies` | Allergies recorded for the order | No |
| Submit | POST `menu.submitGuestOrder` | Submits the order. Generic error if an item is 86'd. | **Yes** |
| After submit | GET `order.getRounds` | Reloads the order's rounds | Yes |

`order.getRounds` input (`orderId` is the order code):

```json
{ "0": { "json": { "orderId": "D5MHYDPC" } } }
```

### Data

`is_available` is the 86 flag. It flipped to `false` when I 86'd the burger; `is_active` didn't change:

```json
{ "id": "526", "name": "Classic Smash Burger", "is_active": true, "is_available": false }
```

---

## Future state

### Splt (guest frontend)

- New **Unavailable** section for 86'd items, separate from **Pending Items**.
- Two buttons on each item: **Replace** opens the menu and calls `order.replaceItem`. **Inquiry** calls `order.requestItemInquiry`.
- An **Override** tag on pending items the waiter overrode.

![Order status page mockup: the 86'd burger in a new Unavailable section, after Inquiry, and after the waiter's override](../../../_assets/mockup-order-status.png)

<sub>Source: `_assets/mockup-order-status.html`</sub>

- The 86'd burger moves to **Unavailable**; the fries stay in **Pending Items**. The guest can still pay for the rest.
- After **Inquiry**, the buttons are disabled and the card shows "Waiter notified".
- If the waiter overrides it, it goes back to **Pending Items** with an **Override** tag.

The waiter sees: `Table 12 asks about Classic Smash Burger (86'd)  [ Override ]`

### SSP backend (API)

**New endpoints**

| Endpoint | Called by | What it does |
|---|---|---|
| `order.replaceItem` | Guest | Swaps the 86'd item for a new one |
| `order.requestItemInquiry` | Guest | Notifies the waiter (order, table, item) |
| `order.overrideItem` | Waiter | Overrides the item and closes the inquiry |

**Changed endpoints**

- `menu.submitGuestOrder`: its error says **which** item is 86'd.
- `order.getOrder`, `order.getRounds`: return the new fields.

**Data**

- New fields on an order item: `override`, `overriddenBy`, `overriddenAt`, `inquiryRequestedAt`, and `replacesItemId` for metrics.
- "Unavailable" isn't stored. It's worked out: a **Pending** item whose `is_available` is `false` and that hasn't been overridden.

### SSP Waiter (waiter app)

- New inquiry request with an **Override** button, which calls `order.overrideItem`.
**Unchanged:** how staff 86 a dish, the `is_available` flag, the menu, waiter approval.

### Edge cases

| Case | What should happen |
|---|---|
| Dish un-86'd mid-replace | Item returns to Pending; Replace fails cleanly |
| Replacement is 86'd too | `order.replaceItem` rejects it |
| Two guests act at once | One wins; the other sees the update |
| Inquiry tapped twice | Second tap does nothing |
| Page is out of date | Server rejects stale writes |

### Test plan

| Level | Test |
|---|---|
| Unit | The unavailable rule, every combination |
| Integration | `order.replaceItem` is atomic; `order.overrideItem` closes the inquiry |
| Integration | `menu.submitGuestOrder`'s error names the right 86'd items |
| Concurrency | 86 racing with Replace; two guests at once |
| End-to-end | 86 a dish in SSP Manager, reload Splt: the item is in Unavailable |
| In a restaurant | Do waiters notice inquiries in time? |