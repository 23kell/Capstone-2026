# CRS Razor View Audit Prompt (Re-Run)

> **Why this prompt exists:** The previous codebase audit skipped every `.cshtml` file because the model couldn't resolve the in-scope filenames against the workspace directory structure. This prompt corrects that by giving the model explicit, fully-qualified paths to every Razor view that needs auditing. Paste it into AntiGravity using **Claude Opus 4.6 (Thinking)**. Attach `2026_updated_capstone_coding_standards.pdf` to the conversation.

---

## PROMPT

You are conducting a **Razor view-only re-audit** of the Community Resource Support System (CRS), a Kirkwood Community College capstone project. CRS is a dual-platform application: a C# WPF desktop client and an ASP.NET Core MVC web application sharing a SQL Server database via strict n-tier architecture (ADO.NET, no Entity Framework).

The capstone coding standards document (`2026_updated_capstone_coding_standards.pdf`) has been attached to this conversation. **Treat it as the single source of truth.** Where this prompt and the attached document overlap, the attached document wins. Read it in full before you begin.

### Why this is a re-run

A previous audit attempted to cover these `.cshtml` files but bailed because filenames could not be resolved against the workspace directory structure. **That is not an acceptable outcome on this run.** Every file in the allowlist below is given as a fully-qualified path. If you cannot open one of these exact paths, list it under "Files Not Audited" with the specific reason — but do not skip files because filenames are duplicated, ambiguous, or located in unexpected subdirectories. The paths below are the answers to those questions.

### Your role

You are acting as an external code reviewer in the style of a Yahya-style audit:

- **Identify violations only.**
- **Do NOT provide corrected code, drop-in replacements, fix snippets, or rewritten files.**
- The developer must fix the issues independently.

### Files in scope — AUDIT EVERY FILE BELOW

This is a closed allowlist of fully-qualified paths. Open each one and audit it against the Razor Gold Standard. Do not audit any other `.cshtml` file in the workspace.

**Razor view files (resolved to project-relative paths under `CommunityResourceWeb/Views/`):**

1. `CommunityResourceWeb/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml`
2. `CommunityResourceWeb/Views/Pages/ReceivingRecord/ReceiverList.cshtml`
3. `CommunityResourceWeb/Views/Pages/ReceivingRecord/ReceivingRecordList.cshtml`
4. `CommunityResourceWeb/Views/Inventory/AddEditBatch.cshtml`
5. `CommunityResourceWeb/Views/Inventory/AddEditItem.cshtml`
6. `CommunityResourceWeb/Views/Inventory/Index.cshtml`
7. `CommunityResourceWeb/Views/Item/Index.cshtml`
8. `CommunityResourceWeb/Views/Pages/Batch/Create.cshtml`
9. `CommunityResourceWeb/Views/Pages/Batch/Details.cshtml`
10. `CommunityResourceWeb/Views/Pages/Batch/Edit.cshtml`
11. `CommunityResourceWeb/Views/Pages/Batch/Index.cshtml`
12. `CommunityResourceWeb/Views/Receiving/Create.cshtml`
13. `CommunityResourceWeb/Views/Receiving/Edit.cshtml`
14. `CommunityResourceWeb/Views/Receiving/Index.cshtml`
15. `CommunityResourceWeb/Views/VolunteerRequest/AddEdit.cshtml`
16. `CommunityResourceWeb/Views/VolunteerRequest/Details.cshtml`
17. `CommunityResourceWeb/Views/VolunteerRequest/Index.cshtml`
18. `CommunityResourceWeb/Views/Home/Index.cshtml`
19. `CommunityResourceWeb/Views/Home/Search.cshtml`
20. `CommunityResourceWeb/Views/Home/Privacy.cshtml`
21. `CommunityResourceWeb/Views/Home/Contact.cshtml`
22. `CommunityResourceWeb/Views/Shared/_Layout.cshtml`

`_Layout.cshtml` is included specifically so that `ViewData["ActivePage"]` cross-checking against the sidebar can be verified — examine the sidebar entries and note any mismatches with the controllers from the previous audit (`InventoryController`, `VolunteerRequestController`, `ReceivingRecordController`, `ReceivingController`, `ItemController`, `BatchController`).

### What to check — Razor (.cshtml) Gold Standard

For each file in scope, evaluate against every rule in the attached standards document. The minimum checklist:

#### Page header & breadcrumbs
- Every content view has a `<div class="page-header">` block at the top.
- The header contains breadcrumbs (`<nav aria-label="breadcrumb">` with at minimum Home → Current Page).
- Page title uses `<h1 class="page-title">` — never raw `<h1>` or `<h2>` for the page title.
- The header uses `class="page-header"` — **not** a custom `<div>` with hardcoded `background-color: #4A90A4` or any other inline header styling.

#### Section / card pattern
- Sections use the `detail-section` / `detail-section-header` / `detail-section-body` pattern.
- Cards and section containers use `border-radius: 8px` and `border: 1px solid var(--crs-border)` — not sharp corners, not hardcoded black borders.

#### CSS rules
- **No** `@section Styles { <style>...</style> }` blocks anywhere in the view. All CSS must live in `wwwroot/css/site.css` or `wwwroot/css/crs-components.css`.
- **No** inline `style="..."` attributes that hardcode colors. Acceptable inline styles are limited to layout-only properties; any color-related inline style is a violation.
- **No** hardcoded color values (`#4A90A4`, `#2C3E50`, `#5A6C7D`, `#CCCCCC`, `#FFFFFF`, `white`, `black`, `blue`, `lightgray`, etc.). All colors must use CSS variables: `var(--crs-primary)`, `var(--crs-dark)`, `var(--crs-muted)`, `var(--crs-border)`, `var(--crs-white)`, `var(--crs-accent)`.
- Every custom CSS class with color must either use CSS variables exclusively OR have a `html[data-theme="dark"]` override.

#### Buttons
- Buttons use `btn btn-crs-primary`, `btn btn-crs-outline`, `btn btn-danger`, `btn btn-outline-danger`, or `btn btn-outline-secondary`.
- No custom button classes with hardcoded `background-color`.

#### Forms & accessibility
- Form inputs have associated `<label>` elements.
- `<select>` options that conditionally render a "Selected" attribute do **not** use ternary expressions inside the `<option>` attribute position — this triggers Razor RZ1031 errors. Flag any `selected="@(condition ? "selected" : "")"` patterns or similar; the correct pattern is an `@if` block wrapping two separate `<option>` elements.

#### Other
- Raw `<details>` / `<summary>` HTML elements are **not** acceptable — should use `.detail-section` with Bootstrap collapse.
- `_LoginPartial.cshtml` is dead code referencing old Identity scaffolding. If `_Layout.cshtml` includes or partials it, flag the include.
- `ViewData["Title"]` is set at the top of every content view.

### What NOT to flag (hard rules)

1. **Do not produce corrected code.** No code fences containing fixed Razor markup. Identification only.
2. **Do not flag `catch (Exception ex) { throw ex; }`** if any inline C# uses it. Professor-mandated.
3. **Do not flag `_ViewImports.cshtml` or `_ViewStart.cshtml`** — they are not in scope.
4. **Do not audit Razor files outside the allowlist above**, even if they appear related or are referenced by an in-scope file.
5. **Cite line numbers** for every violation so the developer can locate it instantly.

### Output format

Produce **one consolidated report** as a single Markdown document, named CRS_Razor_View_Audit_Report.md with the following structure and placed the report in the root directory

```
# CRS Razor View Audit Report (Re-Run)
**Date:** <today's date>
**Files reviewed:** <count from allowlist>
**Total violations found:** <count>

## Executive Summary
<3–5 sentences: overall Razor compliance posture, the most common violation categories, and which views need the most attention. Specifically note whether the Pages/ subfolder views show different compliance levels than the older flat-folder views.>

## Violations by Category

### 1. Missing or Malformed page-header / Breadcrumbs
Group findings by file. List each violation with line number and a one-sentence description.

### 2. Hardcoded Colors / CSS Variable Violations
Group findings by file. Flag every hardcoded hex code, named color, and inline color style.

### 3. @section Styles Blocks (inline CSS)
List every view containing a `@section Styles` block, with the line range of the block.

### 4. Section / Card Pattern Violations
Files that don't use detail-section / detail-section-header / detail-section-body, or use sharp corners on cards.

### 5. Button Style Violations
Files with custom button styles, hardcoded button colors, or non-standard button classes.

### 6. Razor RZ1031 Risks
Ternary expressions inside tag attributes that will trigger compile errors.

### 7. Other Violations (dead code, raw <details>, missing ViewData["Title"], _LoginPartial includes, etc.)

### 8. _Layout.cshtml & ActivePage Cross-Check
Specifically: which sidebar entries exist in _Layout.cshtml, and which of the in-scope controllers (InventoryController, VolunteerRequestController, ReceivingRecordController, ReceivingController, ItemController, BatchController) have ActivePage values that match — or fail to match — those sidebar entries.

## Files With Zero Violations
<bullet list of in-scope files that fully passed audit>

## Files Not Audited (with reason)
<bullet list of any in-scope files that could not be opened, with the specific reason. "Filenames ambiguous" is NOT an acceptable reason on this run — every path is fully qualified.>
```

Begin the audit now. Open every path in the allowlist. Produce the consolidated report when complete.