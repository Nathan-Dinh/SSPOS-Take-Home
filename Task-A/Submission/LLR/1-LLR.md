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

### Splt

- Shows 86'd items in their own **Unavailable** section.
- Lets the guest **Replace** the item or ask the waiter (**Inquiry**).
- Marks items the waiter overrode.

![Order status page mockup: the 86'd burger in a new Unavailable section, after Inquiry, and after the waiter's override](../../../_assets/mockup-order-status.png)

<sub>Source: `_assets/mockup-order-status.html`</sub>

1. **Item is 86'd:** the burger moves to **Unavailable**, and the guest is asked to act. The fries are unaffected, and the guest can still pay for them.
2. **Guest taps Inquiry:** the waiter is notified, and the buttons lock so the guest can't send a second request.
3. **Waiter overrides:** the burger returns to **Pending Items**, tagged **Override**.

### SSPPOS Manager

- Shows the guest's inquiry on the order in **Online orders waiting**, next to the 86'd item.
- Lets the waiter **Override** the item, so it stays in the order.

![Orders page mockup: the guest's inquiry about the 86'd burger, with an Override button](../../../_assets/mockup-waiter-inquiry.png)

<sub>Mockup built on the current Orders page. Source: `_assets/mockup-waiter-inquiry.html`</sub>

### SSPPOS backend (API)

**New endpoints**

| Endpoint | Called by | What it does |
|---|---|---|
| `order.replaceItem` | Guest | Swaps the 86'd item for a new one |
| `order.requestItemInquiry` | Guest | Notifies the waiter (order, table, item) |
| `order.overrideItem` | Waiter | Overrides the item and closes the inquiry |

**Changed endpoints**

- `menu.submitGuestOrder`: its error says **which** item is 86'd.
- `order.getOrder`, `order.getRounds`: return the new fields.

**New fields on an order item**

| Field | Type | Purpose |
|---|---|---|
| `override` | bool | The waiter overrode the 86 |
| `overriddenBy` | waiter ID | Who overrode it |
| `overriddenAt` | timestamp | When |
| `inquiryRequestedAt` | timestamp | When the guest tapped **Inquiry** |
| `replacesItemId` | order item ID | The 86'd item a replacement took the place of (for metrics) |

### Edge cases

| Case | What should happen |
|---|---|
| Dish un-86'd mid-replace | Item returns to Pending; Replace fails cleanly |
| Replacement is 86'd too | `order.replaceItem` rejects it |
| Two guests act at once | One wins; the other sees the update |
| Guest sends an Inquiry | **Replace** and **Inquiry** lock until the waiter responds. A second request does nothing. |
| Guest backs out of Replace | Nothing changes. The item stays in **Unavailable**. |
| Dish 86'd right after the guest adds it | Same flow: the item moves to **Unavailable** |
| Race: the 86 lands before the order request | The order request fails, the error names the item, and it moves to **Unavailable** |
| Page is out of date | Server rejects stale writes |