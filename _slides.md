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
  section.mock h2 { margin-bottom: 16px; }
  .mockrow { display: flex; gap: 40px; align-items: center; }
  .mockrow img { height: 500px; border-radius: 8px; }
  .mockrow .steps p { margin: 0 0 22px; font-size: 24px; line-height: 1.4; }
  img.wide-mock { display: block; height: 430px; margin: 0 auto 18px; border: 1px solid #e5e7eb; border-radius: 8px; }
  .pairs { display: grid; grid-template-columns: 1fr auto 1fr; gap: 28px 28px; align-items: stretch; margin-top: 28px; }
  .pairs .card { padding: 22px 28px; }
  .pairs code { white-space: nowrap; }
  .pairs .card h3 { margin: 0 0 12px; font-size: 30px; }
  .pairs .card p { margin: 0; font-size: 24px; line-height: 1.4; }
  .card.problem { background: #fde8e8; }
  .card.problem h3 { color: #b91c1c; }
  .card.fix { background: #e8f3ec; }
  .card.fix h3 { color: #2e7d32; }
  .arrow-big { align-self: center; font-size: 36px; color: #4a5568; }
  .flow { display: flex; align-items: center; gap: 8px; margin: 6px 0 22px; }
  .step { flex: 1; background: #eef0f3; border: 2px solid #cbd5e1; border-radius: 10px; padding: 10px 12px; font-size: 19px; text-align: center; line-height: 1.25; }
  .step.decision { border-style: dashed; border-color: #14213d; }
  .step.pain { background: #fde8e8; border-color: #c0392b; }
  .arrow { color: #4a5568; font-size: 19px; white-space: nowrap; }
  .todo { background: #fff4e5; border: 2px dashed #c2410c; padding: 2px 8px; }
  section.lead { background: #14213d; color: #e5e7eb; }
  section.lead h1, section.lead h2, section.lead strong { color: #fbfbf8; }
  section.lead h3 { color: #f59e0b; }
  section.lead a { color: #fbbf24; }
  section.lead .small { color: #cbd5e1; }
---

<!-- _class: lead -->
<!-- _paginate: false -->

# SSPPOS take-home

### Software Engineer: multi-hat

Nathan Dinh · December 19, 2026

Track A (Development) · Track D (Build a plugin)

---

## Agenda: 15 minutes

| Time | Part | What's covered |
|---|---|---|
| 3 min | **Part 1:** What I noticed using SSPPOS | What worked, what confused me |
| 6 min | **Track A:** When an 86'd dish is already in a guest's order | The gap, the new flow, what changes, after launch |
| 6 min | **Track D:** End-of-day sales summary plugin | Overview, how it works, demo, SDK feedback, what's next |
| — | How I used AI, then your questions | |

<!--
Keep Part 1 to 3 minutes. Track A and Track D get about 6 minutes each. Track D now ends with SDK feedback and what's next for the plugin, so keep those two slides short.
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

<!-- _class: mock -->

## Splt: what the guest sees

<div class="mockrow">
<img src="_assets/mockup-order-status.png" alt="Order status page mockup: the 86'd burger in a new Unavailable section, after Inquiry, and after the waiter's override">
<div class="steps">

**1. Item is 86'd**
It moves to **Unavailable**. The fries are unaffected, and the guest can still pay for them.

**2. Guest taps Inquiry**
The waiter is notified, and the buttons lock.

**3. Waiter overrides**
It returns to **Pending Items**, tagged **Override**.

</div>
</div>

<!--
Mockup built on the current Splt order status page. Two new things: an Unavailable section for 86'd items, and Replace / Inquiry on each one. Replace opens the menu; backing out changes nothing.
-->

---

<!-- _class: mock -->

## SSPPOS Manager: what the waiter sees

<img class="wide-mock" src="_assets/mockup-waiter-inquiry.png" alt="Orders page mockup: the guest's inquiry about the 86'd burger, with an Override button">

The guest’s inquiry shows on the order in **Online orders waiting**, next to the 86’d item. **Override** keeps it in the order.

<!--
Mockup built on the current Orders page in SSPPOS Manager, where online orders are accepted or turned down. The inquiry includes the order number, the table and the item.
-->

---

## SSPPOS backend: what changes

<div class="cols">
<div>

### New endpoints
| Endpoint | Called by |
|---|---|
| `order.replaceItem` | Guest |
| `order.requestItemInquiry` | Guest |
| `order.overrideItem` | Waiter |

### Changed endpoints
- `menu.submitGuestOrder`: error says **which** item
- `order.getOrder`, `getRounds`: new fields

</div>
<div>

### New fields on an order item
| Field | Purpose |
|---|---|
| `override` | Waiter overrode the 86 |
| `overriddenBy`, `overriddenAt` | Who, and when |
| `inquiryRequestedAt` | Guest tapped **Inquiry** |
| `replacesItemId` | Links a replacement, for metrics |

</div>
</div>

<!--
order.replaceItem swaps the 86'd item for a new one, in one transaction. order.requestItemInquiry notifies the waiter with the order, table and item. order.overrideItem overrides the item and closes the inquiry.

"Unavailable" isn't stored: it's a Pending item whose is_available is false and that hasn't been overridden. Un-86 the dish and it goes back to Pending on its own.
-->

---

## Edge cases I'd worry about

| Case | What should happen |
|---|---|
| Dish un-86'd mid-replace | Item returns to Pending; Replace fails cleanly |
| Replacement is 86'd too | `order.replaceItem` rejects it |
| Two guests act at once | One wins; the other sees the update |
| Guest sends an Inquiry | Both buttons lock until the waiter responds |
| Guest backs out of Replace | Nothing changes; the item stays Unavailable |
| Dish 86'd right after the guest adds it | Same flow: it moves to Unavailable |
| Race: the 86 lands before the order request | Order fails, names the item, which moves to Unavailable |
| Page is out of date | Server rejects stale writes |

---

## After launch: how I'd know it worked

The HLR's success measures:

- Fewer order-status errors caused by 86'd items
- Fewer orders waiting on a waiter override
- More 86'd items **replaced** rather than dropped
- Orders with an 86'd item stay about as large as those without

---

<!-- _class: lead -->

# Track D: Build a plugin

## End-of-day sales summary

---

## Overview

<div class="cols3">
<div class="card">

### Who it's for
Restaurant owners who want to see how each location did each day.

</div>
<div class="card">

### What it does
Adds up each location's sales for the day: orders, subtotal, tax, tips and total.

</div>
<div class="card">

### How a day counts
Paid orders from the date's `since` filter, up to each location's own cutoff time, in its own time zone.

</div>
</div>

<!--
Two decisions the brief left to me:
- When does the day end? At a per-location cutoff in the location's own time zone, not midnight UTC. A bar that closes at 2 a.m. counts those sales on the same day. DST gaps are handled.
- What counts as a sale? An order with status PAID. The start comes from SSPPOS's `since` filter, set to the business date; orders created after the local cutoff are dropped.

Known gap: the start of the day still relies on `since`, not the cutoff in the location's time zone. The fix is to pass the window's start time as `since`.

Generating the same day again replaces the summary, so a late payment is just a re-run.
-->

---

<!-- _class: wide -->

## How it works

<h3 style="margin: 0 32px 4px;">Webhooks: store first, process later</h3>

![w:1100](_assets/plugin-webhooks.svg)

<h3 style="margin: 20px 32px 4px;">End-of-day summary</h3>

<p style="text-align: left; margin: 0 32px;"><img src="_assets/plugin-summary.svg" width="760" alt="Generate event published, fetch PAID orders since the date, keep orders before the local cutoff, sum the totals, upsert the summary row, summary saved"></p>

<div class="legend">
<span class="key new">Green</span> The plugin’s steps
<span class="key">Grey</span> Start and end
<span class="key decision">Dashed</span> A decision
</div>

<!--
Webhooks: SSPPOS calls the webhook. A bad signature gets a 401. A good one is stored (deduped by EventId) and answered with 200 straight away; a background worker processes it later, saving the installation and its time zone, or marking it Removed, then marks the event Processed.

Summary: today a testing endpoint publishes a GenerateEndOfDaySummary internal event. Its observer pages through PAID orders using SSPPOS's `since` filter set to the business date, keeps the ones created before the location's cutoff (in its own time zone), sums them and upserts the row.

Diagram sources: _assets/plugin-webhooks.mmd and _assets/plugin-summary.mmd.
-->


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

<!-- _class: sdk -->

## The SDK: what slowed me down, and what would help

<div class="pairs">
<div class="card problem">

### Problem: hard to find things
The plugin needed three things: webhook setup, signature checks and `GET /orders`. Each one took a lot of navigating to find.

</div>
<div class="arrow-big">→</div>
<div class="card fix">

### Fix: nested, general to specific
High-level pages at the top. The deeper you go, the more specific it gets: **API → Orders → `GET /orders`**.

</div>
<div class="card problem">

### Problem: incomplete schemas
I couldn’t tell which fields could be `null`, so I had to guess while designing my DTOs.

</div>
<div class="arrow-big">→</div>
<div class="card fix">

### Fix: full schemas
A complete schema for each payload, noting which fields are nullable or optional.

</div>
</div>

<!--
Smaller API gaps I hit while building: there's no end-of-day event, so the plugin decides when the day ends. /orders filters by `since` only, so the day's window is cut client-side; an `until` filter and the location's business-day cutoff in the API would help.

Next for the plugin: run each location's summary automatically at its cutoff, send it to the owner by email, handle refunds and voids.
-->

---

## What's next for the plugin

<div class="cols">
<div class="card">

### Automatic end of day
A background worker checks each location. Once its cutoff has passed, it creates that day's summary on its own. No one has to ask for it.

</div>
<div class="card">

### Notify the owner
When a summary is ready, send it to the owner by **email** or **Slack**, so they see the day's numbers without opening anything.

</div>
</div>

<!--
Both build on what's already there.

Automatic end of day: the plugin already runs a background worker for the webhook queue. A second one would wake up regularly, find locations whose cutoff has passed in their own time zone and that have no summary for that day yet, and publish the same GenerateEndOfDaySummary event the testing endpoint publishes today.

Notify the owner: once the summary row is saved, publish a "summary generated" event. An email or Slack observer picks it up and sends the numbers. Adding another channel later is just another observer.
-->

---

## How I used AI

| For | How I used it | What stayed mine |
|---|---|---|
| **Code (Track D plugin)** | Writing the code for the plugin | The design: what it does, how it's structured, and why |
| **Research** | Looking things up while I worked | Deciding what was relevant and what to use |
| **Edge cases** | Auditing my designs for cases I might have missed | Deciding which ones matter and how to handle them |
| **Documentation** | Helping write the docs and the README, and drawing the Mermaid diagrams | The content and the decisions they describe |
| **Presentation** | Drafting the slides, and checking each slide against the code | What goes on each slide, and every claim in it |

> AI helped me build faster and check my work. The thinking and the decisions are mine, and I can explain every one of them.

---

<!-- _class: lead -->

# Thank you

### My questions for you
- **Where is SSPPOS today?** How many restaurants are live, and what’s the focus for the next year?
- **Are there restaurants in the GTA?** I’d like to see one running SSPPOS during a real service.
- **What does a restaurant visit look like?** Setup, training or troubleshooting, and how often would I be on site?

<p class="small">Repo: <a href="https://github.com/Nathan-Dinh/SSPOS-Take-Home">github.com/Nathan-Dinh/SSPOS-Take-Home</a></p>
