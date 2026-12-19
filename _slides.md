---
marp: true
theme: default
paginate: true
size: 16:9
style: |
  section {
    font-family: 'Inter', 'Helvetica Neue', Arial, sans-serif;
    font-size: 26px;
    color: #1f2937;
    background: #fbfbf8;
    padding: 56px 72px;
  }
  h1 { color: #14213d; font-size: 48px; }
  h2 { color: #14213d; font-size: 38px; margin-bottom: 12px; }
  h3 { color: #c2410c; font-size: 26px; margin: 8px 0; }
  strong { color: #14213d; }
  table { font-size: 21px; }
  th { background: #14213d; color: #fbfbf8; }
  code { font-size: 0.85em; background: #eef0f3; }
  pre { font-size: 18px; }
  blockquote { border-left: 6px solid #c2410c; color: #4a5568; font-style: normal; }
  .small { font-size: 20px; color: #4a5568; }
  .cols { display: grid; grid-template-columns: 1fr 1fr; gap: 40px; }
  .cols3 { display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 28px; }
  .card { background: #eef0f3; border-radius: 12px; padding: 22px 28px; }
  .card > :first-child { margin-top: 0; }
  .card > :last-child { margin-bottom: 0; }
  section.spaced h3 { margin: 36px 0 16px; }
  section.spaced h2 + h3 { margin-top: 20px; }
  section.spaced .cols3 { gap: 32px; }
  section.spaced .card { text-align: center; padding: 28px 20px; }
  section.spaced p { margin: 16px 0 0; }
  section.quotes h2 { margin-bottom: 36px; }
  section.quotes .cols { gap: 48px; }
  section.quotes .card { padding: 32px 36px; }
  section.quotes .card h3 { margin-bottom: 16px; line-height: 1.3; }
  section.quotes blockquote { margin-top: 48px; padding: 8px 0 8px 24px; }
  .compare { display: grid; grid-template-columns: 1fr 1fr; gap: 40px; margin-top: 8px; }
  .panel { border-radius: 12px; padding: 20px 28px 12px; }
  .panel.good { background: #e8f3ec; border-top: 6px solid #2e7d32; }
  .panel.bad { background: #fde8e8; border-top: 6px solid #c0392b; }
  .panel h3 { margin: 0; color: #14213d; }
  .panel .tag { margin: 4px 0 10px; font-size: 20px; font-weight: 600; color: #4a5568; }
  .row { padding: 10px 0; border-top: 1px solid rgba(20, 33, 61, 0.15); }
  .row .when { display: block; font-size: 18px; color: #4a5568; }
  .row .sees { display: block; font-size: 22px; }
  section.today h2 { margin-bottom: 28px; }
  section.today .compare { gap: 32px; }
  section.today .panel { padding: 24px 28px 16px; }
  section.today .panel .tag { margin: 6px 0 12px; }
  section.today .row { padding: 12px 0; }
  section.today .row .when { line-height: 1.4; margin-bottom: 4px; }
  section.today .row .sees { line-height: 1.4; }
  section.today blockquote { margin-top: 32px; padding: 6px 0 6px 24px; }
  .hlr { display: grid; grid-template-columns: repeat(4, 1fr); gap: 20px; margin: 20px 0 36px; }
  .hlr .card { padding: 20px 22px; font-size: 22px; line-height: 1.4; border-top: 6px solid #c2410c; }
  .hlr .label { margin: 0; font-size: 18px; font-weight: 600; color: #c2410c; }
  .hlr h3 { margin: 4px 0 10px; color: #14213d; }
  .hlr p { margin: 0; }
  section.wide { padding: 56px 40px; }
  section.wide h2 { margin: 0 32px 40px; }
  section.wide p:has(> img) { margin: 0; text-align: center; }
  section.wide .legend, section.wide blockquote { margin-left: 32px; margin-right: 32px; }
  .legend { display: flex; align-items: center; gap: 14px; margin-top: 36px; font-size: 20px; color: #4a5568; }
  .key { display: inline-block; padding: 4px 12px; border-radius: 6px; font-size: 18px; font-weight: 600; color: #14213d; background: #eef0f3; border: 2px solid #94a3b8; margin-left: 18px; }
  .key:first-child { margin-left: 0; }
  .key.new { background: #e6f4ea; border-color: #2e7d32; }
  .key.decision { background: #fbfbf8; border: 2px dashed #14213d; }
  section.wide blockquote { margin-top: 28px; }
  .flow { display: flex; align-items: center; gap: 8px; margin: 6px 0 22px; }
  .step { flex: 1; background: #eef0f3; border: 2px solid #cbd5e1; border-radius: 10px; padding: 10px 12px; font-size: 19px; text-align: center; line-height: 1.25; }
  .step.decision { border-style: dashed; border-color: #14213d; }
  .step.pain { background: #fde8e8; border-color: #c0392b; }
  .arrow { color: #4a5568; font-size: 19px; white-space: nowrap; }
  .todo { background: #fff4e5; border: 2px dashed #c2410c; padding: 2px 8px; }
  section.lead { background: #14213d; color: #e5e7eb; }
  section.lead h1, section.lead h2, section.lead strong { color: #fbfbf8; }
  section.lead h3 { color: #f59e0b; }
---

<!-- _class: lead -->
<!-- _paginate: false -->

# SSPPOS take-home

### Software Engineer: multi-hat

Nathan Dinh · December 19, 2026

Track A (Development) · Track D (Build a plugin)

---

## Agenda: 15 minutes

| Time | Part |
|---|---|
| 3 min | **Part 1:** What I noticed using SSPPOS |
| 6 min | **Track A:** When an 86'd dish is already in a guest's order |
| 6 min | **Track D:** End-of-day sales summary plugin |
| — | How I used AI |

<!--
Keep Part 1 to 3 minutes. Track A and Track D get about 6 minutes each.
-->

---

<!-- _class: lead -->

# Part 1

## What I noticed using SSPPOS

---

<!-- _class: spaced -->

## What worked well

### 1. It does a lot already

<div class="cols3">
<div class="card">

**SSP Kitchen**
The kitchen screen

</div>
<div class="card">

**SSP Waiter**
The waiter app

</div>
<div class="card">

**SSP Manager**
The admin dashboard

</div>
</div>

Together they cover the common restaurant workflows.

### 2. It gets better with use

Once I understood the intended workflows, the experience improved a lot.

<!--
About 45 seconds. Start positive: it already feels like the OS for restaurants.
-->

---

## What confused me: how the features connect

I kept going back to earlier pages, because the feature I was on needed something set up somewhere else first.

### Menu: about an hour and a half to find out why
<div class="flow">
<span class="step">Make a menu</span><span class="arrow">→</span>
<span class="step">Add an item</span><span class="arrow">→</span>
<span class="step pain">Forget the category</span><span class="arrow">→</span>
<span class="step">Publish the web menu</span><span class="arrow">→</span>
<span class="step decision">Item shows up?</span><span class="arrow">no →</span>
<span class="step pain">Confused: expected it there</span>
</div>

### Customization
<div class="flow">
<span class="step">Click Customization</span><span class="arrow">→</span>
<span class="step">Add a customization</span><span class="arrow">→</span>
<span class="step decision">Shows up?</span><span class="arrow">no →</span>
<span class="step pain">Confused: what does the selection rule mean?</span>
</div>

<p class="small">Red: where I got stuck. Nothing on the page told me what was missing.</p>

<!--
About a minute. Menu: items only appear online once they have both a menu and a category, and nothing told me that. Customization: I created one without knowing what its selection rule meant or how to set it.
-->

---

<!-- _class: quotes -->

## What owners and servers might think

<div class="cols">
<div class="card">

### “What do I set up next?”
Without guidance, they misconfigure things.

</div>
<div class="card">

### “This doesn’t work. Why are we using it?”
A broken workflow feels like SSPPOS’s fault, not theirs.

</div>
</div>

> **Bottom line:** great on paper, but hard to set up without a developer. Guided setup and clear warnings would fix most of it.

<!--
About a minute. End on the fix, not the criticism.

"What do I set up next?": owners and servers who don't often use dashboards need setup to guide them step by step. Example: a warning that an item has no category and won't show on the online menu.

"Why are we using it?": when a workflow breaks, they won't see a setting they missed. They'll see a system that gets in their way, get frustrated, and may stop using SSPPOS.

Bottom line: on paper, SSPPOS is fantastic software for restaurants to deploy. But today there are too many gaps between its workflows to find your way around it without a developer's help.
-->

---

<!-- _class: lead -->

# Track A: Development

## When an 86'd dish is already in a guest's order

---

<!-- _class: today -->

## How 86 works today

<div class="compare">
<div class="panel good">
<h3>Web menu: before ordering</h3>
<p class="tag">✓ The guest is warned</p>
<div class="row"><span class="when">Before opening the menu</span><span class="sees">Crossed out, <b>“Sold out”</b></span></div>
<div class="row"><span class="when">While browsing</span><span class="sees">Checkout button disabled</span></div>
<div class="row"><span class="when">While it’s in the cart</span><span class="sees">Error on submit, order blocked</span></div>
</div>
<div class="panel bad">
<h3>Splt: after ordering</h3>
<p class="tag">✗ The guest is stuck</p>
<div class="row"><span class="when">After the order is placed</span><span class="sees"><b>Nothing.</b> A waiter must override it at approval</span></div>
<div class="row"><span class="when">Guest sends to kitchen</span><span class="sees">Request rejected, generic error box</span></div>
<div class="row"><span class="when">Guest taps + on the item</span><span class="sees">Count goes up, then snaps back, error</span></div>
</div>
</div>

> The web menu protects the guest **before** they order. Splt doesn’t help them **after**.

---

<!-- _class: spaced -->

## The gap, and why this one first

> **The gap:** an item in a placed order is 86'd. The guest isn't told, and the order is stuck until a waiter steps in.

### Why this one first

<div class="cols3">
<div class="card">

**The guest can’t fix it**
The web menu already warns them.

</div>
<div class="card">

**Saves the sale**
The guest swaps the item instead of dropping it.

</div>
<div class="card">

**Small to build**
Reuses what exists. One new tag.

</div>
</div>

<!--
The gap: a guest's pending item is 86'd. They aren't told, they hit an unexplained error, and the order is stuck until a waiter steps in. They feel they did something wrong, when they could fix it themselves.

1. It's the only 86 case the guest can't resolve. All web-menu cases already warn them.
2. It's a second chance to sell. A guest sent back to the menu replaces the item instead of dropping it.
3. It's small. It reuses the menu, pending approval and the waiter override. The only new data is an Override tag.
-->

---

## HLR: what we'll build, and for whom

<div class="hlr">
<div class="card"><p class="label">HLR-1</p><h3>Flag it</h3><p>An 86'd pending item moves to a new <b>Conflict</b> section. The guest is told.</p></div>
<div class="card"><p class="label">HLR-2</p><h3>Give a choice</h3><p>Each item in Conflict gets <b>Replace</b> and <b>Inquiry</b>.</p></div>
<div class="card"><p class="label">HLR-3</p><h3>Replace</h3><p>The guest picks another menu item. It goes to Pending.</p></div>
<div class="card"><p class="label">HLR-4</p><h3>Inquiry</h3><p>The guest asks the waiter to override. Yes: back to Pending, tagged <b>Override</b>. No: stays in Conflict.</p></div>
</div>

### Who it’s for

<div class="cols3">
<div><b>Guests</b><br>Told right away, and they decide</div>
<div><b>Restaurant</b><br>The sale isn’t lost</div>
<div><b>Waiters</b><br>Override only when asked, still approve everything</div>
</div>

<!--
HLR-1: An 86'd pending item moves to a new Conflict section, and the guest is notified.
HLR-2: Each item in Conflict has two buttons: Replace and Inquiry.
HLR-3: Replace lets the guest swap the item for another from the menu. The new item goes to Pending items.
HLR-4: Inquiry asks the waiter to override the item, for when the kitchen can still make it. If the waiter agrees, the item goes back to Pending with an Override tag. If they decline, it stays in Conflict and the guest is told, so they can choose Replace instead.
-->

---

<!-- _class: wide -->

## The new flow

![w:1200](_assets/new-flow.svg)

<div class="legend">
<span class="key new">Green</span> New steps
<span class="key">Grey</span> Today’s flow, unchanged
<span class="key decision">Dashed</span> A decision
</div>

> Waiters still approve every replacement and override before it reaches the kitchen.

<!--
Walk it left to right. If nothing is 86'd, the guest goes straight to notifying the waiter, as today. If an item is 86'd, it moves to Conflict (HLR-1), the guest chooses Replace or Inquiry (HLR-2), and either way it ends back in Pending (HLR-3, HLR-4). From there it's today's flow.

Diagram source: _assets/new-flow.mmd, the HLR flow from Task-A/Submission/HLR/1-HLR.md, turned sideways and condensed to fit.
-->

---

<!-- _class: spaced -->

## LLR: how it works today

<div class="flow">
<span class="step">Page loads<br><code>order.getOrder</code></span><span class="arrow">→</span>
<span class="step">Each item has <code>is_available</code></span><span class="arrow">→</span>
<span class="step pain">86'd item not flagged</span><span class="arrow">→</span>
<span class="step">Submit<br><code>menu.submitGuestOrder</code></span><span class="arrow">→</span>
<span class="step pain">Generic error</span>
</div>

<div class="cols3">
<div class="card">

**Page already knows**
It just doesn’t show it.

</div>
<div class="card">

**Server already rejects**
It doesn’t say which item.

</div>
<div class="card">

**Stale until reload**
No live update while the page is open.

</div>
</div>

<!--
SSP's guest pages use tRPC. On load, one batched request (order.getOrder, order.getGuestLock, menu.getSafetyDefinitions, allergy.getOrderAllergies). order.getOrder returns each item with is_available, based on the dish's current availability. I captured is_available flipping from true to false when I 86'd the Classic Smash Burger; is_active stayed true.

On submit, menu.submitGuestOrder (POST) fails with a generic error if an item is 86'd. Then order.getRounds (GET) reloads the rounds.

So most of what this feature needs already exists. Add-ons have no is_available, so they can't be 86'd.
-->

---

## LLR: data

**"In Conflict" is worked out, not stored:**

```
orderItem.status == Pending  AND  NOT orderItem.is_available  AND  NOT orderItem.override
```

`is_available` already comes back from `order.getOrder`. Un-86 the dish, and the item goes back to Pending on its own. The server checks it again on every write.

| New order-item field | Purpose |
|---|---|
| `override`, `overriddenBy`, `overriddenAt` | The **Override** tag, and who set it when |
| `inquiryRequestedAt` | Set when the guest taps **Inquiry** |
| `replacesItemId` | Links a replacement to the 86'd item, for metrics |

---

## LLR: components and endpoints

<div class="cols">
<div>

### Guest: order status
- New **Conflict** section, with **Replace** / **Inquiry**
- Pending list shows an **Override** tag
- Menu opened from Replace knows the item being replaced

### Waiter: approval
- Inquiry request with an **Override** button

</div>
<div>

### Changed
- `order.getOrder`, `order.getRounds`: return the new fields
- `menu.submitGuestOrder`: says **which** item is 86'd

### New (tRPC mutations)
| Mutation | Who |
|---|---|
| `order.replaceItem` | Guest |
| `order.requestItemInquiry` | Guest |
| `order.overrideItem` | Waiter |

</div>
</div>

<!--
order.replaceItem: adds the new item and removes the 86'd one, in one transaction.
order.requestItemInquiry: sets inquiryRequestedAt and notifies the waiter.
order.overrideItem: sets the override fields and closes the inquiry.
Unchanged: how staff 86 a dish, the is_available flag, the menu, waiter approval, the override itself.
-->

---

## Edge cases I'd worry about

| Case | What should happen |
|---|---|
| Dish un-86'd mid-replace | Item returns to Pending; Replace fails cleanly |
| Replacement is 86'd too | Server rejects it |
| Two guests act at once | One wins; the other sees the update |
| Inquiry tapped twice | Second tap does nothing |
| Page is out of date | Server rejects stale writes |
| An add-on runs out | Not covered: add-ons can’t be 86'd |

<!--
Open questions: can the guest send the rest of the order while an item is in Conflict (assumed yes)? What if the waiter won't override (maybe a Decline button)? What if the guest never acts? Should the page refresh on its own so an 86 shows without a reload?
-->

---

## Test plan: how I'd know it works

| Level | What I'd test |
|---|---|
| **Unit** | The Conflict rule: every combination of status, `is_available` and `override` |
| **Integration** | Replace is atomic: never both items, never neither. Override closes the inquiry |
| **Concurrency** | 86 racing with Replace; two guests on one order |
| **End-to-end** | 86 a dish in SSP Manager, reload Splt: the item is in Conflict |
| **In a restaurant** | Do waiters notice inquiries in time? |

### After launch: the HLR's success measures
- Fewer order-status errors caused by 86'd items
- Fewer orders waiting on a waiter override
- More 86'd items **replaced** rather than dropped
- Orders with an 86'd item stay about as large as those without

---

<!-- _class: lead -->

# Track D: Build a plugin

## End-of-day sales summary

---

## What it does, and for whom

**For the owner:** one row per location per business day.

| Order count | Subtotal | Tax | Tips | Total |
|---|---|---|---|---|

### Two decisions the brief left to me
- **When does the day end?** At a per-location cutoff in the **location's own time zone**, not midnight UTC. A bar that closes at 2 a.m. counts those sales on the same day. DST gaps are handled.
- **What counts as a sale?** An order with status **PAID**, created inside that business-day window.

Generating the same day again **replaces** the summary, so a late payment is just a re-run.

---

## How it works

```
 SSPPOS ──webhook──► POST /webhooks/ssp ──► verify X-SSP-Signature
                                            │
                                 store event (dedupe by EventId)
                                            │
                          background worker picks up the queue
                                            │
           installation.created ──► save installation + location time zone
           installation.removed ──► mark installation Removed

 Generate summary ──► work out the day's window (time zone + cutoff)
                  ──► GET /orders?status=PAID  (paged)
                  ──► sum the totals ──► upsert EndOfDaySummaries
```

<p class="small">ASP.NET Core (.NET 10), SQLite + EF Core. Layers: Api · Presentation · Application · Domain · Infrastructure.</p>

---

## Choices I made

| Choice | Why |
|---|---|
| **Store first, process later** | Answer SSPPOS fast. A crash mid-processing doesn't lose the event; it's retried |
| **Dedupe by `EventId`**, one row per status change | Redelivered webhooks are safe, and I get a history of each event for free |
| **Verify the signature** on every webhook | Only SSPPOS can create or remove installations |
| **One Active installation per location** | Reinstalls keep old rows; summaries keep their history |
| **ASP.NET Core** over Express (ADR-001) | Built-in DI, background services, strong async |
| **Dev console** script | One menu to install tools, set secrets, start ngrok and test |

---

## Demo, and how it's tested

<div class="cols">
<div>

### Run it
```
Task-D/_scripts/dev-console.sh
```
1. Config: tools, secrets, database, ngrok
2. Start: API + public webhook URL
3. Test: send `installation.created`, then generate a summary

</div>
<div>

### Tests
<span class="todo">[Add at least one test: required by the brief]</span>

Suggested first test: `BusinessDay.Window`
- a normal day in `America/Toronto`
- the spring-forward and fall-back days
- a 2 a.m. cutoff

Plus: a saved sample webhook payload → the installation is stored.

</div>
</div>

---

## Learning the SDK

<div class="cols3">
<div>

### Easy
- [e.g. Developer Portal "Send test webhook"]
- [e.g. signed webhooks, clear headers]

</div>
<div>

### Hard
- **No end-of-day event:** the plugin has to decide when a day ends
- Orders are filtered by `since` only, so the day's window is cut client-side
- [ ]

</div>
<div>

### What I'd improve
- An `until` filter on `/orders`
- The location's business-day cutoff in the API
- [ ]

</div>
</div>

### Next for the plugin
Run each location's summary automatically at its cutoff · send it to the owner by email · handle refunds and voids

---

## How I used AI

| For | How I used it | What stayed mine |
|---|---|---|
| **Code (Track D plugin)** | Writing the code for the plugin | The design: what it does, how it's structured, and why |
| **Research** | Looking things up while I worked | Deciding what was relevant and what to use |
| **Edge cases** | Auditing my designs for cases I might have missed | Deciding which ones matter and how to handle them |
| **Documentation** | Helping write the docs, including the Mermaid diagrams | The content and the decisions they describe |
| **Presentation** | Drafting the slides and tightening my notes | Every claim, checked against my own code and write-ups |

> AI helped me build faster and check my work. The thinking and the decisions are mine, and I can explain every one of them.

---

<!-- _class: lead -->

# Thank you

### My questions for you
- [How do restaurants usually handle an 86 with orders already placed?]
- [What do owners ask for most that SSPPOS doesn't do yet?]
- [What does a typical week look like across the hats?]

<p class="small">Repo: [link]</p>
