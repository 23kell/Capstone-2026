# CRS Codebase Audit Prompt

> **Instructions for use:** Paste the entire prompt block below into AntiGravity using one of the available models (Claude Opus 4.6 Thinking is recommended for depth; Claude Sonnet 4.6 Thinking is a faster alternative). Attach `2026_updated_capstone_coding_standards.pdf` to the conversation so the model has the canonical standard to enforce against. Have the project (CommunityResourceSystem) loaded as the workspace so all files in the screenshot are accessible.

---

## PROMPT

You are conducting a **codebase audit** of the Community Resource Support System (CRS), a Kirkwood Community College capstone project. CRS is a dual-platform application: a C# WPF desktop client and an ASP.NET Core MVC web application sharing a SQL Server database via strict n-tier architecture (ADO.NET, no Entity Framework).

The capstone coding standards document (`2026_updated_capstone_coding_standards.pdf`) has been attached to this conversation. **Treat it as the single source of truth.** Where this prompt and the attached document overlap, the attached document wins. Read it in full before you begin.

### Your role

You are acting as an external code reviewer in the style of a Yahya-style audit:

- **Identify violations only.**
- **Do NOT provide corrected code, drop-in replacements, fix snippets, or rewritten files.**
- The developer must fix the issues independently. Your job is to surface and document them, not to solve them.

This is a **closed allowlist**. Audit every file on this list. **Do not audit anything else, even if it is open in the workspace, referenced by these files, or appears related.** If a file on this list does not exist in the workspace, note it under "Files Not Audited" with reason "not found."
 
Where a filename appears more than once in the workspace under different folders (e.g., multiple `Index.cshtml` under different controller view folders), audit **every instance** and disambiguate each in the report by its full relative path.
 
**WPF XAML pages / windows:**
- `ViewVolunteerRequests.xaml`
- `ViewInventory.xaml`
- `ReceiverList.xaml`
- `AddEditVolunteerRequest.xaml`
- `AddEditBatch.xaml`
- `AddEditInventory.xaml`
- `ReceivingRecordList.xaml`
- `CreateEditReceivingRecord.xaml` 
- `MainWindow.xaml`
**WPF code-behind:**
- `ViewVolunteerRequests.xaml.cs`
- `AddEditInventory.xaml.cs`
- `ViewInventory.xaml.cs`
- `ReceiverList.xaml.cs`
- `ReceivingRecordList.xaml.cs`
- `AddEditBatch.xaml.cs`
- `CreateEditReceivingRecord.xaml.cs`
- `AddEditVolunteerRequest.xaml.cs`
- `MainWindow.xaml.cs`
**Razor views (.cshtml):**
- `Views/ReceivingRecord/CreateEditReceivingRecord.cshtml`
- `Views/Inventory/AddEditBatch.cshtml`
- `Views/ReceivingRecord/ReceivingRecordList.cshtml`
- `Views/ReceivingRecord/ReceiverList.cshtml`
- `Views/Inventory/AddEditItem.cshtml`
- `Views/VolunteerRequest/AddEdit.cshtml`
- `Views/VolunteerRequest/Details.cshtml`
- `Views/Home/Search.cshtml`
- `Views/Home/Privacy.cshtml`
- `Views/Home/Contact.cshtml`
- `Views/Shared/_Layout.cshtml`
- `Views/Pages/Admin/Index.cshtml`
- `Views/VolunteerRequest/Index.cshtml`
- `Views/Inventory/Index.cshtml`
- `Views/Home/Index.cshtml`
- `Views/Home/Search.cshtml`
- **All `Index.cshtml` instances visible in the screenshot** 
**MVC Controllers:**
- `InventoryController.cs`
- `VolunteerRequestController.cs`
- `ReceivingRecordController.cs`
- `ReceivingController.cs`
- `ItemController.cs`
- `BatchController.cs`
**Manager interfaces:**
- `IReceivingRecordManager.cs`
- `IBatchManager.cs`
- `IVolunteerManager.cs`
**Manager implementations:**
- `ReceivingRecordManager.cs`
- `BatchManager.cs`
- `VolunteerManager.cs`
**Accessor interfaces:**
- `IVolunteerAccessor.cs`
- `IReceivingRecordAccessor.cs`
- `IItemAccessor.cs`
- `IBatchAccessor.cs`
**Accessor implementations:**
- `ReceivingRecordAccessor.cs`
- `ItemLocationDataAccess.cs`
- `VolunteerAccessor.cs`
- `ItemAccessor.cs`
- `BatchAccessor.cs`
**Accessor fakes:**
- `VolunteerAccessorFake.cs`
- `ReceivingRecordAccessorFake.cs`
- `BatchAccessorFakes.cs`
**Domain / DataObject classes:**
- `Status.cs`
- `Group.cs`
- `Volunteer.cs`
- `Item.cs`
- `PerishableBatch.cs`
- `ReceivingRecord.cs`
**ViewModels:**
- `ReceiverListRowViewModel.cs`
- `BatchViewModels.cs`
**Tests:**
- `ReceivingRecordTests.cs`
- `BatchManagerTests.cs`
- `VolunteerManagerTests.cs`
**Application root:**
- `Program.cs`

### What to check

For each file, evaluate compliance against **every applicable rule** in the attached standards document. At minimum, the audit must cover:

#### 1. WPF XAML Gold Standard
- `MaxHeight="485"` and `MaxWidth="850"` present on `<Page>`
- `Background="White"` on `<Page>`
- Three-row Grid layout with header `Height="50"`, content stretch, footer `Height="65"`
- Header row uses a flat solid color (no `LinearGradientBrush`), `FontSize="20"`, `FontWeight="Bold"`, `Foreground="White"`
- Content `<Border>`: `BorderBrush="#CCCCCC"`, `BorderThickness="1"`, `Margin="10"`, `Padding="15"`, no `DropShadowEffect`, no `CornerRadius`
- Form labels: `Foreground="#4A90A4"`, `FontWeight="Bold"` (never `DemiBold`), `Margin="0,0,0,5"`
- Form inputs: `Height="30"`, `Margin="0,0,0,15"`
- `CornerRadius="5"` only on inner banners/info boxes, never on the outer Grid.Row="1" content border
- Footer button bar: `Background="#F5F5F5"`, top-only border `BorderThickness="0,1,0,0"`, right-aligned buttons
- Buttons: use `Style="{StaticResource BtnPrimary|BtnDanger|BtnSuccess|BtnNeutral|BtnMuted|BtnTeal|BtnWarning}"` — never inline `Background`/`Foreground`
- Primary button color is **NOT** `#4A90A4` (teal) — teal is reserved for headers and labels only
- Action buttons live in the footer bar, not inside the `<ScrollViewer>`

#### 2. Razor (.cshtml) Gold Standard
- Every content view has a `<div class="page-header">` with breadcrumbs (Home → Current Page minimum)
- `<h1 class="page-title">` is used — never raw `<h1>` or `<h2>` for page titles
- No custom header divs with hardcoded `background-color: #4A90A4`
- Sections use the `detail-section` / `detail-section-header` / `detail-section-body` pattern
- **No** `@section Styles { <style>...</style> }` blocks — all CSS lives in `wwwroot/css/site.css` or `wwwroot/css/crs-components.css`
- **No** hardcoded colors (`#4A90A4`, `blue`, `black`, `white`, `lightgray`, etc.) — must use CSS variables (`var(--crs-primary)`, `var(--crs-dark)`, `var(--crs-muted)`, `var(--crs-border)`, `var(--crs-white)`, `var(--crs-accent)`)
- All cards / sections use `border-radius: 8px` and `border: 1px solid var(--crs-border)`
- Buttons use `btn-crs-primary`, `btn-crs-outline`, `btn-danger`, `btn-outline-secondary` — no custom hardcoded button styles
- Every custom CSS class with color uses CSS variables OR has a `html[data-theme="dark"]` override
- `_LoginPartial.cshtml` should be flagged as dead code if present
- Raw `<details>`/`<summary>` flagged — should use `.detail-section` with Bootstrap collapse
- `ViewData["ActivePage"]` must be set in every controller action that returns a content view (verifiable by cross-checking controllers against views)

#### 3. N-Tier Architecture (Both Platforms)
- **Web controllers**: NO `new SomeManager()` in field declarations or constructors — must use constructor injection with interface types (`IServiceProviderManager`, etc.)
- **`Program.cs`**: every manager registered with `AddScoped` against its interface
- **WPF pages**: direct manager instantiation IS acceptable (no DI container in WPF) — do **not** flag this
- **No Entity Framework anywhere** — flag any `DbContext`, `DbSet`, `using Microsoft.EntityFrameworkCore`, `.Include(...)`, or LINQ-to-Entities patterns
- All data access goes through accessor classes using ADO.NET (`SqlConnection`, `SqlCommand`, stored procedures)
- **Scope violations vs. n-tier violations** — distinguish carefully:
  - Manager instantiated with `new` in a field declaration in a controller, or missing DI registration in `Program.cs` → **scope violation**
  - Controller calling an accessor directly, manager calling a different feature's accessor, presentation layer importing DAL types → **n-tier violation**

#### 4. Manager / Accessor / Domain Layer
- Managers depend on accessor **interfaces** (`I*Accessor`), not concrete classes
- Accessor fakes (implementing DAL interfaces) belong in the `DataAccessFakes` project — flag if found in `LogicLayerTests`
- Manager fakes (implementing logic-layer interfaces) belong in `LogicLayerTests` — flag if found in `DataAccessFakes`
- Fake accessor IDs must use the **99100+ range** to avoid collision with real `IDENTITY(10000,1)` IDs — flag any fake using IDs in the 10000–99099 range
- Domain objects are POCOs — no business logic, no DB calls, no manager references

#### 5. Exception Handling (Professor-Mandated)
- `catch (Exception ex) { throw ex; }` is **REQUIRED** by the professor
- **NEVER flag this pattern as a code smell, anti-pattern, or violation.** Do not suggest `throw;` instead of `throw ex;`. This is non-negotiable.
- Flag only if exceptions are **swallowed** (caught and ignored with no rethrow) or caught with overly broad logging that hides the original exception

#### 6. XML Documentation Block Format
Every public method, constructor, and class should carry a doc block with **all six fields filled in** — no blank fields:
```
/// Creator:
/// Created:
/// Summary:
/// Last Updated By:
/// Last Updated:
/// What Was Changed:
```
Flag missing blocks, blank fields, or blocks missing required fields.

#### 7. SQL Files
- SQL files are full replacements (DB rebuilt from scratch at launch)
- Flag any `ALTER TABLE` statements — schema changes belong in the original `CREATE TABLE`
- Stored procedures must follow `sp_verb_table_criterion` naming
- Flag stored procedures named with PascalCase, camelCase, or other inconsistent conventions

#### 8. Other Cross-Cutting Concerns
- Razor inline C# in tag attributes: ternary expressions inside `<option>` attribute positions cause RZ1031 — flag and recommend `@if` blocks wrapping separate elements
- Active page highlighting: `ViewData["ActivePage"]` string must match a sidebar entry in `_Layout.cshtml`
- Cookie-based auth uses `ClaimTypes.NameIdentifier` for UserID — flag any divergence
- Theme/settings persistence: cookies on web (cleared server-side on logout, gated by auth check in layout); WPF uses `Application.Resources` `DynamicResource` bindings (reset on logout/startup, restored after login via `SetUpUI`) — flag deviations

### Output format

Produce **one consolidated report** as a single Markdown document, named CRS_Codebase_Audit_Report.md with the following structure and placed the report in the root directory:

```
# CRS Codebase Audit Report
**Date:** <today's date>
**Files reviewed:** <count>
**Total violations found:** <count>

## Executive Summary
<3–5 sentences: overall compliance posture, the most common violation categories, and which areas need the most attention>

## Violations by Category
For each category below, list every file that has a violation in that category. Under each file, list violations with line numbers (or XAML element names) and a one-sentence description of what rule was broken. Do NOT include corrected code. Do NOT include "suggested fix" sections.

### 1. WPF XAML Gold Standard Violations
### 2. Razor (.cshtml) Gold Standard Violations
### 3. N-Tier Architecture Violations
### 4. Scope Violations (DI / instantiation issues)
### 5. Manager / Accessor / Domain Layer Violations
### 6. Fake Accessor / Test Layer Violations
### 7. XML Documentation Violations
### 8. SQL / Stored Procedure Violations
### 9. Other Violations (Razor RZ1031, ActivePage, auth claims, theme persistence, dead code, etc.)

## Files With Zero Violations
<bullet list of files that fully passed audit>

## Files Not Audited (with reason)
<bullet list of any files skipped, with the reason — e.g., binary, generated, out of scope>
```

### Hard rules for the audit

1. **Do not produce corrected code under any circumstance.** No code fences containing fixed XAML, fixed Razor, or fixed C#. The report is identification-only.
2. **Do not flag `catch (Exception ex) { throw ex; }`.** It is professor-mandated.
3. **Do not flag direct manager instantiation in WPF pages.** WPF has no DI container — this is expected.
4. **Cite line numbers or element names** for every violation so the developer can locate it instantly.
5. **Group violations by category, then by file** — not by file then by category. This makes patterns across the codebase visible.
6. **If a file passes**, list it under "Files With Zero Violations" — do not silently omit it.
7. **If you skip a file**, explain why under "Files Not Audited."
8. **Be specific.** "Header doesn't follow standard" is not acceptable. "Line 14: header `<Border>` uses `LinearGradientBrush` — standard requires flat solid color" is acceptable.
9. **Cross-check controllers against views** for `ViewData["ActivePage"]` — a view-level check alone is insufficient.
10. **Read the attached `2026_updated_capstone_coding_standards.pdf` first.** Anything in that document that is not summarized above must still be enforced.

Begin the audit now. Produce the consolidated report when complete.