# Core concepts

Seven design decisions that separate this from a generic CRUD application. Each
one comes from how manufacturing execution systems actually behave on a plant
floor. They are the parts worth reading, and the parts worth asking about.

---

## 1. Recipe versioning and approval

A recipe is not a single row. The same product can have several recipe versions,
and only an **approved** version may be used by production.

Why it matters: recipes change while production continues. If a system simply
overwrites the recipe, work orders already in progress silently change their
material requirements. Versioning plus an explicit approval step means a work
order is bound to the exact version that was approved when it was released.

A withdrawn approval must not silently break running production — the work order
keeps the version it captured.

Implemented in: Recipe module. Entities `Recipe`, `RecipeVersion`.

---

## 2. Work order state transitions

A work order moves `Draft -> Released -> InProgress -> Completed`. Transitions
are explicit actions with their own rules and permissions, not field updates.

Why it matters: releasing a work order is a business event — it checks the recipe
is approved, materials are available, and the equipment is free. Exposing that as
`PUT /api/workorders/{id}` with a status field would let any caller skip the
checks. Each transition therefore gets its own endpoint.

Implemented in: Work Order module. `WorkOrderStatusHistory` records every change.

---

## 3. Aging rules

Materials and intermediate compounds have a limited usable life. Lots past their
aging window are blocked from consumption; a supervisor can override with a
recorded reason.

Why it matters: in a chemical process, an expired intermediate changes the
properties of the final product. The rule has to live in the system rather than
in operator discipline. The override exists because real plants need it — but it
is logged, not silent.

Implemented in: Inventory module.

---

## 4. Adjustments and scrapping with a reason

Stock is never silently corrected. Every adjustment and every scrapped lot
carries a reason code and an operator.

Why it matters: unexplained inventory movement makes traceability worthless. If a
lot disappears without a recorded reason, a later audit cannot reconstruct what
went into a product.

Implemented in: Inventory module. Entity `InventoryAdjustment`.

---

## 5. Consumption is calculated differently per stage

Material consumption is not one formula. Each process stage deducts stock at a
different moment and by a different rule:

| Stage | When stock is deducted | Quantity used |
|-------|------------------------|---------------|
| Powder Weighing | at bag completion | **measured weight** from the scale |
| Mixing stages | at batch start | **BOM rate x batch size**, calculated |

Why it matters: a weighing station has a scale, so the real consumed weight is
known and should be used. A mixer does not weigh what it takes from a bin, so the
only available figure is the planned rate times the batch size. Forcing both into
one rule would either lose accuracy where it exists, or invent precision where it
does not.

This is the decision most likely to be asked about in review. The answer is that
the deduction rule follows what the equipment can actually measure.

Implemented in: Production module.

---

## 6. Draft records are transferred to confirmed records

Material consumption is first accumulated in `MaterialIssueDraft` while a lot is
in production, then transferred to `MaterialIssue` when the lot completes.

Why it matters: a lot in progress may be cancelled, re-run, or corrected. Writing
straight to the confirmed table would mean deleting and rewriting confirmed
records, which destroys the audit trail. The draft table absorbs the churn; the
confirmed table only ever receives completed, final data.

Implemented in: Production module.

---

## 7. Inspection is a gate, not a report

A final-stage lot may only be released downstream after inspection results fall
within spec limits. The release check is enforced by the system, not by a report
someone reads.

Why it matters: a quality step that only records results is advisory. A quality
step that blocks the next transaction is a control. The second is what a
manufacturing execution system is for.

Implemented in: Inspection module. Entities `InspectionSpec`, `InspectionResult`.
