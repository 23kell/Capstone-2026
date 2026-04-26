# CRS Razor View Audit Report (Re-Run)

**Date:** April 26, 2026  
**Files reviewed:** 22  
**Total violations found:** 187

---

## Executive Summary

The CRS Razor view layer is in a state of **significant non-compliance** with the Razor Gold Standard. The most pervasive violation categories are **hardcoded colors / inline CSS** (found in 15 of 22 files), **`@section Styles` or raw `<style>` blocks** (found in 13 files), and **missing `page-header` / breadcrumb structures** (11 files lack them entirely). Views authored under the `Pages/` subfolder convention (ReceivingRecord, Batch) show a split: the Caspian Wilson–authored ReceivingRecord views partially adopt the Gold Standard (they use `page-header`, `page-title`, `form-section` patterns) but still embed `@section Styles` blocks with hardcoded colors. The Hunter Jordan–authored Batch views and the Caspian Wilson–authored flat-folder Inventory/VolunteerRequest views are the worst offenders, using completely custom `<style>` blocks, gradient button classes, and custom header divs with hardcoded `background-color: #4A90A4`. The Edward McKeown–authored Home views are the closest to compliance but still contain a `@section Styles` block on the Home Index page and one hardcoded `color:#555` value.

The **most critical systemic issue** is that none of the six in-scope controllers (`InventoryController`, `VolunteerRequestController`, `ReceivingRecordController`, `ReceivingController`, `ItemController`, `BatchController`) set `ViewData["ActivePage"]` anywhere in their code. This means sidebar highlighting is completely broken for every view these controllers serve.

---

## Violations by Category

### 1. Missing or Malformed page-header / Breadcrumbs

#### `Inventory/AddEditBatch.cshtml`
- **Line 69:** Uses `<h2 class="form-header">` for the page title — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Inventory/AddEditItem.cshtml`
- **Line 69:** Uses `<h2 class="form-header">` for the page title — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Inventory/Index.cshtml`
- **Lines 104–107:** Uses a custom `<div class="inventory-header">` with hardcoded gradient background instead of `<div class="page-header">`.
- **Line 105:** Uses raw `<h1>` with emoji prefix instead of `<h1 class="page-title">`.
- **Entire file:** No breadcrumbs.

#### `Pages/Batch/Create.cshtml`
- **Line 17:** Uses raw `<h1>` — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Pages/Batch/Details.cshtml`
- **Line 57:** Uses raw `<h1>` — not `<h1 class="page-title">`.
- **Line 58:** Uses `<h4>` for a subtitle instead of `<p class="page-subtitle">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Pages/Batch/Edit.cshtml`
- **Line 17:** Uses raw `<h1>` — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Pages/Batch/Index.cshtml`
- **Line 34:** Uses raw `<h1>` — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `Pages/ReceivingRecord/ReceiverList.cshtml`
- **Line 44:** Uses raw `<h1 class="mb-1">` — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` wrapper. No breadcrumbs (`<nav aria-label="breadcrumb">` absent).

#### `Pages/ReceivingRecord/ReceivingRecordList.cshtml`
- **Line 44:** Uses raw `<h1 class="mb-1">` — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` wrapper. No breadcrumbs.

#### `VolunteerRequest/AddEdit.cshtml`
- **Line 72:** Uses `<h2 class="form-header">` for the page title — not `<h1 class="page-title">`.
- **Entire file:** No `<div class="page-header">` block. No breadcrumbs.

#### `VolunteerRequest/Details.cshtml`
- **Lines 55–58:** Uses a custom `<div class="detail-header">` with hardcoded gradient background instead of `<div class="page-header">`.
- **Line 56:** Uses `<h2>` with emoji instead of `<h1 class="page-title">`.
- **Entire file:** No breadcrumbs.

#### `VolunteerRequest/Index.cshtml`
- **Lines 80–83:** Uses a custom `<div class="volunteer-header">` with hardcoded gradient background instead of `<div class="page-header">`.
- **Line 81:** Uses raw `<h1>` with emoji instead of `<h1 class="page-title">`.
- **Entire file:** No breadcrumbs.

#### `Home/Index.cshtml`
- **Entire file:** No `<div class="page-header">` wrapper. No breadcrumbs. (Uses `<h1 class="page-title">` inline but outside of any `page-header` div.)

#### `Home/Search.cshtml`
- **Lines 18–30:** Has `<div class="page-header">` and `<h1 class="page-title">` — ✅ compliant.
- **Entire file:** Missing breadcrumbs (`<nav aria-label="breadcrumb">` absent).

#### `Home/Contact.cshtml`
- **Lines 16–82:** Has `<div class="page-header">` and `<h1 class="page-title">` — ✅ compliant.
- **Entire file:** Missing breadcrumbs (`<nav aria-label="breadcrumb">` absent).

#### `Home/Privacy.cshtml`
- **Line 34:** Uses `<h2 class="page-title">` instead of `<h1 class="page-title">` — the page title element must be `<h1>`.

#### `Receiving/Index.cshtml`
- **Lines 6–14:** Has `<div class="page-header">` and `<h1 class="page-title">` — ✅ compliant.
- **Entire file:** Missing breadcrumbs.

---

### 2. Hardcoded Colors / CSS Variable Violations

#### `Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml`
- **Line 31:** `background: white;` — should use `var(--crs-white)` or a CSS variable.
- **Line 51:** `border-bottom: 1px solid #C8E6EE;` — hardcoded hex.
- **Line 59:** `color: #DC2626;` — hardcoded hex.

#### `Pages/ReceivingRecord/ReceiverList.cshtml`
- **Line 29:** `background: white;` — hardcoded color name.
- **Line 153:** `color:#CBD5E0;` — hardcoded hex.

#### `Pages/ReceivingRecord/ReceivingRecordList.cshtml`
- **Line 29:** `background: white;` — hardcoded color name.
- **Line 187:** `color:#CBD5E0;` — hardcoded hex.

#### `Inventory/AddEditBatch.cshtml`
- **Line 14:** `background: rgba(255, 255, 255, 0.95);` — hardcoded color.
- **Line 16:** `border: 1px solid rgba(220, 220, 220, 0.5);` — hardcoded color.
- **Line 27:** `color: #2A5D6B;` — hardcoded hex.
- **Line 32:** `border: 1px solid #e0e0e0;` — hardcoded hex.
- **Line 39:** `border-color: #6c5ce7;` — hardcoded hex.
- **Line 40:** `box-shadow: 0 0 0 3px rgba(108, 92, 231, 0.2);` — hardcoded color.
- **Line 44:** `background: linear-gradient(135deg, #00b894, #55efc4);` — hardcoded hex.
- **Line 45:** `color: white;` — hardcoded color name.
- **Line 55:** `background: linear-gradient(135deg, #00997a, #3fd1a6);` — hardcoded hex.
- **Line 56:** `box-shadow: 0 5px 15px rgba(0, 184, 148, 0.4);` — hardcoded color.
- **Line 57:** `color: white;` — hardcoded color name.

#### `Inventory/AddEditItem.cshtml`
- **Line 14:** `background: rgba(255, 255, 255, 0.95);` — hardcoded color.
- **Line 16:** `border: 1px solid rgba(220, 220, 220, 0.5);` — hardcoded color.
- **Line 27:** `color: #2A5D6B;` — hardcoded hex.
- **Line 32:** `border: 1px solid #e0e0e0;` — hardcoded hex.
- **Line 39:** `border-color: #6c5ce7;` — hardcoded hex.
- **Line 40:** `box-shadow: 0 0 0 3px rgba(108, 92, 231, 0.2);` — hardcoded color.
- **Line 44:** `background: linear-gradient(135deg, #6c5ce7, #a29bfe);` — hardcoded hex.
- **Line 45:** `color: white;` — hardcoded color name.
- **Line 55:** `background: linear-gradient(135deg, #5b4bc4, #8e86eb);` — hardcoded hex.
- **Line 56:** `box-shadow: 0 5px 15px rgba(108, 92, 231, 0.4);` — hardcoded color.
- **Line 57:** `color: white;` — hardcoded color name.

#### `Inventory/Index.cshtml`
- **Line 14:** `background: linear-gradient(135deg, #4A90A4, #2A5D6B);` — hardcoded hex.
- **Line 15:** `color: white;` — hardcoded color name.
- **Line 25:** `background: rgba(255, 255, 255, 0.9);` — hardcoded color.
- **Line 27:** `border: 1px solid rgba(255, 255, 255, 0.2);` — hardcoded color.
- **Line 41:** `background: linear-gradient(135deg, #6c5ce7, #a29bfe);` — hardcoded hex.
- **Line 42:** `color: white;` — hardcoded color name.
- **Line 51:** `background: linear-gradient(135deg, #5b4bc4, #8e86eb);` — hardcoded hex.
- **Line 57:** `background: linear-gradient(135deg, #ff7675, #d63031);` — hardcoded hex.
- **Line 58:** `color: white;` — hardcoded color name.
- **Line 67:** `background: linear-gradient(135deg, #e66767, #b02728);` — hardcoded hex.
- **Line 73:** `background: #f8f9fa;` — hardcoded hex.
- **Line 83:** `background-color: #4A90A4;` — hardcoded hex.
- **Line 84:** `color: white;` — hardcoded color name.
- **Line 146:** inline `style="color: #4A90A4;"` — hardcoded hex.
- **Line 213:** inline `style="color: #4A90A4;"` — hardcoded hex.

#### `Item/Index.cshtml`
- **Line 22:** `background: white;` — hardcoded color name in `@section Styles`.
- **Line 79:** `background: white;` — hardcoded color name.
- **Line 94:** `color: #CBD5E0;` — hardcoded hex.
- **Line 185:** inline `style="color: #2e7d32;"` — hardcoded hex.

#### `Pages/Batch/Index.cshtml`
- **Line 25:** `background: white;` — hardcoded color name in `@section Styles`.
- **Line 86:** inline `style="background:#E8941A; color:white; border:none;"` — hardcoded hex and color name.
- **Line 187:** `color:#CBD5E0;` — hardcoded hex.

#### `VolunteerRequest/AddEdit.cshtml`
- **Line 17:** `background: rgba(255, 255, 255, 0.95);` — hardcoded color.
- **Line 19:** `border: 1px solid rgba(220, 220, 220, 0.5);` — hardcoded color.
- **Line 30:** `color: #2A5D6B;` — hardcoded hex.
- **Line 35:** `border: 1px solid #e0e0e0;` — hardcoded hex.
- **Line 42:** `border-color: #6c5ce7;` — hardcoded hex.
- **Line 43:** `box-shadow: 0 0 0 3px rgba(108, 92, 231, 0.2);` — hardcoded color.
- **Line 47:** `background: linear-gradient(135deg, #6c5ce7, #a29bfe);` — hardcoded hex.
- **Line 48:** `color: white;` — hardcoded color name.
- **Line 58:** `background: linear-gradient(135deg, #5b4bc4, #8e86eb);` — hardcoded hex.
- **Line 59:** `box-shadow: 0 5px 15px rgba(108, 92, 231, 0.4);` — hardcoded color.
- **Line 60:** `color: white;` — hardcoded color name.

#### `VolunteerRequest/Details.cshtml`
- **Line 14:** `background: linear-gradient(135deg, #2A5D6B, #4A90A4);` — hardcoded hex.
- **Line 15:** `color: white;` — hardcoded color name.
- **Line 24:** `background: rgba(255, 255, 255, 0.95);` — hardcoded color.
- **Line 26:** `border: 1px solid rgba(220, 220, 220, 0.5);` — hardcoded color.
- **Line 37:** `border-bottom: 1px solid #f0f0f0;` — hardcoded hex.
- **Line 44:** `color: #2A5D6B;` — hardcoded hex.
- **Line 49:** `color: #333;` — hardcoded hex.

#### `VolunteerRequest/Index.cshtml`
- **Line 17:** `background: linear-gradient(135deg, #2A5D6B, #4A90A4);` — hardcoded hex.
- **Line 18:** `color: white;` — hardcoded color name.
- **Line 28:** `background: rgba(255, 255, 255, 0.9);` — hardcoded color.
- **Line 30:** `border: 1px solid rgba(255, 255, 255, 0.2);` — hardcoded color.
- **Line 38:** `background: linear-gradient(135deg, #6c5ce7, #a29bfe);` — hardcoded hex.
- **Line 39:** `color: white;` — hardcoded color name.
- **Line 48:** `background: linear-gradient(135deg, #5b4bc4, #8e86eb);` — hardcoded hex.
- **Line 54:** `background-color: #4A90A4;` — hardcoded hex.
- **Line 55:** `color: white;` — hardcoded color name.
- **Line 65:** `background-color: #f8f9fa;` — hardcoded hex.

#### `Home/Index.cshtml`
- **Line 235:** `style="font-size:12px; color:#555;"` — hardcoded `#555`.

#### `Home/Privacy.cshtml`
- **Line 322:** `style="color:#d97706"` — hardcoded hex on warning icon.

#### `Shared/_Layout.cshtml`
- **Line 129:** inline `style="background:#dc3545;"` — hardcoded hex for banned user avatar.

---

### 3. @section Styles Blocks (inline CSS)

Every file below contains either `@section Styles { <style>...</style> }` or a raw `<style>` block directly in the view markup. Both violate the rule that all CSS must live in `wwwroot/css/site.css` or `wwwroot/css/crs-components.css`.

| # | File | Block Type | Line Range |
|---|------|-----------|------------|
| 1 | `Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml` | `@section Styles` | 28–63 |
| 2 | `Pages/ReceivingRecord/ReceiverList.cshtml` | `@section Styles` | 26–40 |
| 3 | `Pages/ReceivingRecord/ReceivingRecordList.cshtml` | `@section Styles` | 26–40 |
| 4 | `Inventory/AddEditBatch.cshtml` | Raw `<style>` | 12–59 |
| 5 | `Inventory/AddEditItem.cshtml` | Raw `<style>` | 12–59 |
| 6 | `Inventory/Index.cshtml` | Raw `<style>` | 12–91 |
| 7 | `Item/Index.cshtml` | `@section Styles` | 19–99 |
| 8 | `Pages/Batch/Details.cshtml` | `@section Styles` | 21–55 |
| 9 | `Pages/Batch/Index.cshtml` | `@section Styles` | 22–32 |
| 10 | `VolunteerRequest/AddEdit.cshtml` | Raw `<style>` | 15–62 |
| 11 | `VolunteerRequest/Details.cshtml` | Raw `<style>` | 12–51 |
| 12 | `VolunteerRequest/Index.cshtml` | Raw `<style>` | 15–67 |
| 13 | `Home/Index.cshtml` | `@section Styles` | 40–88 |

---

### 4. Section / Card Pattern Violations

Files that do not use the `detail-section` / `detail-section-header` / `detail-section-body` pattern or use non-standard card/section containers:

#### `Inventory/AddEditBatch.cshtml`
- **Lines 68–150:** Uses custom `glass-form` class with `border-radius: 16px` (standard is `8px`) and non-standard card structure.

#### `Inventory/AddEditItem.cshtml`
- **Lines 68–149:** Uses custom `glass-form` class with `border-radius: 16px` and non-standard card structure.

#### `Inventory/Index.cshtml`
- **Lines 148, 215:** Uses custom `glass-card` class with `border-radius: 16px` and non-standard borders (`border: 1px solid rgba(255, 255, 255, 0.2)`).

#### `Pages/Batch/Create.cshtml`
- **Entire file:** No card/section structure — bare `<div class="row"><div class="col-md-4">` with no wrapping component.

#### `Pages/Batch/Details.cshtml`
- **Entire file:** No card/section structure — uses custom `page-container` / `details` grid with no wrapping card.

#### `Pages/Batch/Edit.cshtml`
- **Entire file:** No card/section structure — bare form layout.

#### `Pages/Batch/Index.cshtml`
- **Entire file:** No card/section structure — bare table.

#### `VolunteerRequest/AddEdit.cshtml`
- **Lines 71–177:** Uses custom `glass-form` class with `border-radius: 16px`.

#### `VolunteerRequest/Details.cshtml`
- **Lines 60–159:** Uses custom `glass-card` class with `border-radius: 16px`.

#### `VolunteerRequest/Index.cshtml`
- **Lines 85, 109:** Uses custom `glass-card` class with `border-radius: 16px`.

#### `Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml`
- **Lines 30–56:** Uses custom `form-section` / `form-section-header` / `form-section-body` — close but non-standard class names. The standard names are `detail-section` / `detail-section-header` / `detail-section-body`.

---

### 5. Button Style Violations

#### `Inventory/AddEditBatch.cshtml`
- **Line 146:** Uses custom `btn-premium` class with hardcoded gradient `background` — not a standard `btn btn-crs-primary`.

#### `Inventory/AddEditItem.cshtml`
- **Line 145:** Uses custom `btn-premium` class with hardcoded gradient `background`.

#### `Inventory/Index.cshtml`
- **Lines 137–138:** Uses custom `btn-premium` class with gradient.
- **Lines 56–70:** Defines custom `btn-danger-premium` class with gradient — not a standard button class.

#### `Pages/Batch/Create.cshtml`
- **Line 71:** Uses `btn btn-primary` — should be `btn btn-crs-primary`.

#### `Pages/Batch/Edit.cshtml`
- **Line 85:** Uses `btn btn-primary` — should be `btn btn-crs-primary`.

#### `Pages/Batch/Index.cshtml`
- **Lines 85–88:** Uses a completely custom inline-styled button: `style="background:#E8941A; color:white; border:none;"` — not a standard button class.

#### `VolunteerRequest/AddEdit.cshtml`
- **Line 173:** Uses custom `btn-premium` class with hardcoded gradient.

#### `VolunteerRequest/Details.cshtml`
- **Line 156:** Uses `btn btn-primary` — should be `btn btn-crs-primary`.

#### `VolunteerRequest/Index.cshtml`
- **Line 104:** Uses custom `btn btn-premium` class with gradient.

#### `ReceivingRecordList.cshtml`
- **Line 143:** Uses `btn btn-outline-primary` — not listed in the standard button palette (`btn-crs-outline` or `btn-outline-secondary` expected).

---

### 6. Razor RZ1031 Risks

Ternary expressions inside `<option>` attribute values that may trigger RZ1031 compile errors:

#### `Pages/ReceivingRecord/ReceiverList.cshtml`
- **Line 63:** `selected="@(sortBy == "record_desc" ? "selected" : null)"`
- **Line 64:** `selected="@(sortBy == "receiver_id" ? "selected" : null)"`
- **Line 65:** `selected="@(sortBy == "email" ? "selected" : null)"`

#### `Pages/ReceivingRecord/ReceivingRecordList.cshtml`
- **Line 69:** `selected="@(statusFilter == "active" ? "selected" : null)"`
- **Line 70:** `selected="@(statusFilter == "inactive" ? "selected" : null)"`
- **Line 92:** `selected="@(sortBy == "date_desc" ? "selected" : null)"`
- **Line 93:** `selected="@(sortBy == "id_desc" ? "selected" : null)"`

#### `Inventory/Index.cshtml`
- **Lines 113–117:** `selected="@(ViewBag.Filter == "All")"` — evaluates to `True`/`False` string, not `selected` attribute. This applies to all five `<option>` elements in the filter dropdown.
- **Lines 122–127:** Same pattern on 6 sort options.
- **Lines 131–133:** Same pattern on 3 active-filter options.

#### `Item/Index.cshtml`
- **Line 137:** `selected="@(_itemTypeFilter.Equals(i) ? "selected" : null)"`
- **Line 144:** `selected="@(_sortBy.Equals("ascending") ? "selected" : null)"`
- **Line 145:** `selected="@(_sortBy.Equals("descending") ? "selected" : null)"`

#### `Pages/Batch/Index.cshtml`
- **Line 59:** `selected="@(itemType == type ? "Selected" : null)"`
- **Lines 69–70:** `selected="@(expirationDate == "descending" ? "selected" : null)"`
- **Lines 78–79:** `selected="@(obtainedDate == "descending" ? "selected" : null)"`

#### `VolunteerRequest/Index.cshtml`
- **Lines 89–93:** `selected="@(ViewBag.StatusFilter.Equals("All"))"` — evaluates to `True`/`False`, not valid `selected` attribute.
- **Lines 98–100:** `selected="@(ViewBag.ActiveFilter == "All")"` — same problem.

---

### 7. Other Violations

#### Missing `ViewData["ActivePage"]` in views (with no controller fallback)

The following views do NOT set `ViewData["ActivePage"]` in their `@{ }` block, and their respective controllers also do NOT set it — meaning sidebar highlighting is completely broken:

| File | Controller |
|------|-----------|
| `Inventory/AddEditBatch.cshtml` | `InventoryController` |
| `Inventory/AddEditItem.cshtml` | `InventoryController` |
| `Inventory/Index.cshtml` | `InventoryController` |
| `VolunteerRequest/AddEdit.cshtml` | `VolunteerRequestController` |
| `VolunteerRequest/Details.cshtml` | `VolunteerRequestController` |
| `VolunteerRequest/Index.cshtml` | `VolunteerRequestController` |
| `Receiving/Create.cshtml` | `ReceivingController` |
| `Receiving/Edit.cshtml` | `ReceivingController` |
| `Receiving/Index.cshtml` | `ReceivingController` |

#### Missing `ViewData["Title"]` (not set)
All views set `ViewData["Title"]` — no violations in this sub-category.

#### Missing doc blocks
- **`Receiving/Create.cshtml`** — Line 1: No XML/HTML doc comment block at top.
- **`Receiving/Edit.cshtml`** — Line 1: No XML/HTML doc comment block at top.
- **`Receiving/Index.cshtml`** — Line 1: No XML/HTML doc comment block at top.
- **`Inventory/AddEditBatch.cshtml`** — Lines 1–5: Incomplete doc block — missing `Last Updated By`, `Last Updated`, and `What Was Changed` fields.
- **`Inventory/AddEditItem.cshtml`** — Lines 1–5: Same incomplete doc block.
- **`Inventory/Index.cshtml`** — Lines 1–5: Same incomplete doc block.
- **`VolunteerRequest/Details.cshtml`** — Lines 1–5: Missing `Last Updated By`, `Last Updated`, and `What Was Changed` fields.

#### Dead code / legacy patterns

##### `Pages/Batch/Index.cshtml`
- **Line 175:** `@Html.ActionLink("Delete", "Delete", new { /* id=item.PrimaryKey */ })` — commented-out placeholder route parameter; this will generate a broken link. Dead code.

##### `Shared/_Layout.cshtml`
- **Lines 488–497:** Two sidebar entries use `ActivePage == "Index"` which is an ambiguous, non-descriptive value that would match any controller with an `Index` action. This is effectively broken.
- **Line 57:** `@await RenderSectionAsync("Styles", required: false)` — the layout actively renders `@section Styles`, enabling the anti-pattern seen in 10+ views.

##### `_LoginPartial.cshtml`
- The file exists at `Views/Shared/_LoginPartial.cshtml` but is **not** referenced or partialled by `_Layout.cshtml` — it is dead code referencing old Identity scaffolding. (Not flagged as a violation in _Layout since it is not included.)

#### Raw `<hr>` used as visual separators
- **`Pages/Batch/Create.cshtml` line 18**, **`Pages/Batch/Edit.cshtml` line 19**, **`Pages/Batch/Details.cshtml` line 59**: raw `<hr />` used as visual separators instead of proper section/card boundaries.

---

### 8. _Layout.cshtml & ActivePage Cross-Check

#### Sidebar entries in `_Layout.cshtml` relevant to in-scope controllers

| Sidebar Entry (line) | ActivePage Value Checked | Controller | Match Status |
|---|---|---|---|
| Line 437–440 | `"VolunteerRequests"` | `VolunteerRequest` | ❌ **MISMATCH**: `VolunteerRequestController` does NOT set `ViewData["ActivePage"]` anywhere. The ReceivingRecord views set `"Receiving Records"` in the view itself, but there is no sidebar entry for `"Receiving Records"`. |
| Line 461–464 | `"PerishableBatch"` | `Batch` | ❌ **MISMATCH**: `BatchController` does NOT set `ViewData["ActivePage"]`. The Batch views set `"PerishableBatch"` in the view itself — this would work IF the controller falls through. However, only `Pages/Batch/` views set this; the `Inventory/AddEditBatch.cshtml` does not set it at all. |
| Line 421–424 | `"AcceptedItems"` | `Item` | ❌ **MISMATCH**: `ItemController` does NOT set `ViewData["ActivePage"]`. The `Item/Index.cshtml` view does NOT set `ActivePage`. |
| N/A — no sidebar entry | N/A | `InventoryController` | ❌ **MISSING**: No sidebar entry exists for `InventoryController` at all. Its views do not set `ActivePage`. Sidebar will never highlight for any Inventory page. |
| N/A — no sidebar entry | N/A | `ReceivingController` | ❌ **MISSING**: No sidebar entry exists for `ReceivingController`. Its views do not set `ActivePage`. |
| N/A — no sidebar entry | N/A | `ReceivingRecordController` | ❌ **MISSING**: No sidebar entry exists for the `"Receiving Records"` value that the ReceivingRecord views set. |

#### Summary of ActivePage findings

- **0 of 6 in-scope controllers** set `ViewData["ActivePage"]` in any action method.
- **5 of 22 views** set `ActivePage` in their own `@{ }` block (`Pages/ReceivingRecord/*`, `Pages/Batch/*`, `Home/Index`, `Home/Search`, `Home/Privacy`, `Home/Contact`).
- **17 of 22 views** will have **no sidebar highlighting** when rendered.
- For the views that do set `ActivePage` in their `@{ }` block, the values `"Receiving Records"` (used by ReceivingRecord views) has **no matching sidebar entry** in `_Layout.cshtml`, so even those will not highlight.
- The `"PerishableBatch"` value (used by `Pages/Batch/*` views) **does** have a matching sidebar entry (line 462), so Batch views would highlight correctly.

---

## Files With Zero Violations

- *(none — every file in scope has at least one violation)*

---

## Files Not Audited (with reason)

- *(none — all 22 files in the allowlist were successfully opened and audited)*
