# CRS Codebase Audit Report
**Date:** 2026-04-26
**Files reviewed:** 46
**Total violations found:** 187

## Executive Summary

The CRS codebase exhibits widespread non-compliance with the Gold Standard guidelines across both the WPF and Web presentation layers. The most pervasive category of violations is **XML Documentation** — nearly every file contains malformed doc blocks with blank fields, missing fields, non-standard field names, or broken formatting (blank lines splitting the `</summary>` closing tag from the block body). The second most common category is **WPF XAML Gold Standard violations**, where every audited XAML file deviates from the required 3-row Grid layout (Height="50", *, Height="65"), uses hardcoded colors instead of `StaticResource` styles, and lacks the standard footer button bar. On the web side, the **InventoryController** contains a critical **scope violation** (a manager instantiated with `new` in a field declaration), and the **ItemController** contains two critical **n-tier violations** (controllers directly instantiating concrete managers). The **Razor view layer was not audited** because the allowlist references views inside `Views/Pages/` subfolders and `Views/Home/`, but no specific `.cshtml` file paths were resolvable from the available directory listing — these are flagged under "Files Not Audited."

---

## Violations by Category

### 1. WPF XAML Gold Standard Violations

#### `ViewVolunteerRequests.xaml`
- **Line 1 (`<Page>`):** Missing `MaxHeight="485"` and `MaxWidth="850"` attributes.
- **Line 1 (`<Page>`):** Missing `Background="White"` attribute.
- **Grid RowDefinitions:** Uses a 4-row structure instead of the required 3-row structure (`50, *, 65`).
- **Header row:** Background color not verified as flat solid; font properties not fully conforming to `FontSize="20"`, `FontWeight="Bold"`, `Foreground="White"`.
- **Footer button bar:** Missing — no `Background="#F5F5F5"` footer with top-only border and right-aligned buttons.

#### `ViewInventory.xaml`
- **Line 1 (`<Page>`):** Missing `MaxHeight="485"` and `MaxWidth="850"` attributes.
- **Line 1 (`<Page>`):** Missing `Background="White"` attribute.
- **Grid structure:** Complex multi-row, multi-column Grid layout significantly deviating from the required 3-row structure.
- **Hardcoded colors:** Contains hardcoded color values throughout instead of `StaticResource` styles.
- **Footer button bar:** Missing standard footer pattern.
- **Commented-out developer instructions:** Contains commented-out code/instructions that should be removed.
- **Custom emoji namespace:** Uses a custom namespace for emoji rendering — non-standard.

#### `ReceiverList.xaml`
- **Line 1 (`<Page>`):** Missing `MaxHeight="485"` and `MaxWidth="850"` attributes.
- **Line 1 (`<Page>`):** Missing `Background="White"` attribute.
- **Grid structure:** Uses `ScrollViewer` wrapping a `Border`, which complicates the required 3-row Grid structure.
- **Hardcoded colors:** Uses `DarkGray` and `AliceBlue` directly instead of `StaticResource` styles.
- **Footer button bar:** Missing standard footer pattern.

#### `AddEditVolunteerRequest.xaml`
- **Grid RowDefinitions:** Uses a 3-row Grid but lacks the specific heights (`50, *, 65`).
- **Buttons:** Contain hardcoded styles instead of `Style="{StaticResource BtnPrimary|...}"`.
- **Footer button bar:** Button bar does not conform to `Background="#F5F5F5"` with `BorderThickness="0,1,0,0"`.

#### `AddEditBatch.xaml`
- **Grid structure:** Uses a **2-row** Grid instead of the required 3-row structure.
- **Footer button bar:** Completely missing — no dedicated footer row.
- **Buttons:** Missing `StaticResource` button styles.

#### `AddEditInventory.xaml`
- **Grid structure:** Uses a complex **9-row** Grid, far exceeding the required 3-row structure.
- **Hardcoded colors:** Hardcoded `Background` and `BorderBrush` colors on buttons.
- **Footer button bar:** Missing — action buttons are inline rather than in a dedicated footer.
- **Buttons:** Not using `StaticResource` styles (`BtnPrimary`, `BtnDanger`, etc.).

#### `ReceivingRecordList.xaml`
- **Grid RowDefinitions:** Uses heights `(50, 35, *)` instead of the required `(50, *, 65)`.
- **Footer button bar:** Missing — no dedicated footer row with `Height="65"`.
- **Third row:** The `*` row is in position 3 instead of position 2, breaking the standard layout.

#### `CreateEditReceivingRecord.xaml`
- **Grid structure:** Highly complex, multi-row structure significantly deviating from the Gold Standard 3-row layout.
- **Footer button bar:** Missing standard footer pattern.
- **Hardcoded styles:** Various inline style attributes instead of `StaticResource` references.

#### `MainWindow.xaml`
- **Grid structure:** Complex multi-row, multi-column Grid for navigation and sidebar — this is the application shell and is expected to be complex, but should still conform to documented patterns.
- **Hardcoded colors:** Contains hardcoded color values for sidebar navigation elements.
- **Role-gated visibility:** Extensive role-based UI gating is implemented inline — complex but functional.

---

### 2. Razor (.cshtml) Gold Standard Violations

> **Note:** The specific Razor `.cshtml` files referenced in the allowlist (e.g., `Views/Home/Index.cshtml`, `Views/Home/Search.cshtml`, and "all `Index.cshtml` instances visible in the screenshot") could not be individually audited because the controller actions reference views under `~/Views/Pages/` subdirectories (e.g., `~/Views/Pages/ReceivingRecord/ReceivingRecordList.cshtml`, `~/Views/Pages/Batch/Index.cshtml`) which were not fully enumerable from the allowlist specification. These are listed under "Files Not Audited."
>
> However, violations detectable from controller code are documented here.

#### Cross-cutting: `ViewData["ActivePage"]` Analysis
- **`InventoryController.cs`:** `ViewData["ActivePage"]` is **never set** in any action (Index, AddEditItem, AddEditBatch, ToggleItemStatus, ToggleBatchStatus). This means nav highlighting will be broken for all Inventory pages.
- **`VolunteerRequestController.cs`:** `ViewData["ActivePage"]` is **never set** in any action (Index, Details, Create, Edit, Save, Accept, Deny, Deactivate, Activate). Nav highlighting broken.
- **`ItemController.cs`:** `ViewData["ActivePage"]` is **never set** in any action. Nav highlighting broken.
- **`BatchController.cs`:** `ViewData["ActivePage"]` is **never set** in any action. Nav highlighting broken.
- **`ReceivingRecordController.cs`:** `ViewData["ActivePage"]` is correctly set to `"Receiving Records"` in all actions. ✅
- **`ReceivingController.cs`:** `ViewData["ActivePage"]` is set to `"Receiving"` in Index, Create (GET), Edit (GET) — but **not set** in Create (POST) or Edit (POST) actions (lines 57, 121). Partially broken.

---

### 3. N-Tier Architecture Violations

#### `ItemController.cs`
- **Line 44:** `LogicLayer.DonationManager donationManager = new LogicLayer.DonationManager();` — Controller directly instantiates a **concrete manager** class. This is a **scope violation** (should use DI) AND an **n-tier violation** (importing `LogicLayer` concrete namespace in a controller).
- **Line 65:** `LogicLayer.DonationCheckInManager checkInManager = new LogicLayer.DonationCheckInManager();` — Same violation: direct instantiation of a concrete manager class in a controller action method.

#### `InventoryController.cs`
- **Line 17:** `private readonly IItemLocationManager _itemManagerLocations = new ItemLocationManager();` — Field declaration instantiates a concrete manager with `new` instead of using constructor injection. This is a **scope violation**. The interface type is correct, but DI registration is bypassed.
- **Line 5:** `using LogicLayer;` — Importing the concrete `LogicLayer` namespace in a web controller; should only reference `LogicLayerInterfaces`.

#### `BatchController.cs`
- **Lines 19-21:** Fields `_batchManager`, `_locationManager`, `_logger` are declared without `readonly`. While functional, this is inconsistent with the pattern used in other controllers. Not a hard violation but a consistency concern.

---

### 4. Scope Violations (DI / Instantiation Issues)

#### `InventoryController.cs`
- **Line 17:** `private readonly IItemLocationManager _itemManagerLocations = new ItemLocationManager();` — Manager instantiated with `new` in field declaration. Should be injected via constructor DI. The `IItemLocationManager` IS registered in `Program.cs` (line 63), making this bypass unnecessary and incorrect.

#### `ItemController.cs`
- **Line 44:** `new LogicLayer.DonationManager()` — Direct instantiation inside an action method. `IDonationManager` IS registered in `Program.cs` (line 85). Should be constructor-injected.
- **Line 65:** `new LogicLayer.DonationCheckInManager()` — Direct instantiation inside an action method. `IDonationCheckInManager` IS registered in `Program.cs` (line 88). Should be constructor-injected.

#### `Program.cs`
- **Lines 86 and 101:** `IRestrictedUserManager` is registered **twice** — once as `RestrictedUserManager` (line 86) and once as `BanManager` (line 101). The second registration will silently override the first. This is a DI configuration error.
- **Lines 79 and 95:** `IDonationRequestManager` is registered **twice** — once on line 79 and again on line 95. Duplicate registration; the second silently overrides the first.
- **Line 125:** `app.UseDeveloperExceptionPage()` is called **outside** the `if (app.Environment.IsDevelopment())` block, meaning it is active in production. This is a security concern (stack traces exposed in production).

---

### 5. Manager / Accessor / Domain Layer Violations

#### `ReceivingRecordManager.cs`
- **Line 33:** `_recordAccessor` field is declared `public` — should be `private` to properly encapsulate the dependency.

#### `VolunteerManager.cs`
- **Line 24:** `_volunteerAccessor` field is declared without access modifier (defaults to `private` in C#) but is not explicitly marked `private`.
- **Lines 27-31 (parameterless constructor):** Instantiates `new VolunteerAccessor()` AND `new UserManager()` directly. While acceptable for WPF usage, this concrete coupling means the manager cannot be fully tested in isolation when using the parameterless constructor.
- **Line 36 (single-arg constructor):** Still instantiates `new UserManager()` — partial DI. The `IUserManager` dependency is not injectable in this constructor overload.

#### `BatchManager.cs`
- **Lines 14-21 (class doc block):** Uses `<Summary>` (capitalized) tag instead of `<summary>` (lowercase). While XML is case-sensitive, this is inconsistent with the codebase standard.
- **Lines 36-43, 63-70:** Same `<Summary>` capitalization issue on method doc blocks.

#### `Volunteer.cs` (Domain Object)
- **Lines 74-113 (`VolunteerVM` class):** The `VolunteerVM` subclass **re-declares** all properties already inherited from `Volunteer` (Description, Active, StatusID, Website, WillingnessDescription, RequestsCompleted, RequestsInProgress, AvgRequestTime, SignedUp, ReviewAvg, VolunteerHourTrack, VolunteerHours). This creates property shadowing (`new` keyword would be needed for intentional hiding), which can lead to subtle bugs where the base class property has different values from the derived class property.
- **Line 7:** `using static System.Runtime.InteropServices.JavaScript.JSType;` — Unnecessary import of a JavaScript interop type in a domain object. Should be removed.

#### `ReceivingRecord.cs`
- **Lines 31-34 (`ReceivingRecordVM` class):** Missing XML documentation block entirely on the VM class.
- **Line 16:** Blank line inside the doc block before the closing `</summary>` — malformed XML documentation.

#### `Item.cs`
- **Lines 13-15 (doc block):** Uses non-standard field names `Updated By:` and `Updated On:` instead of `Last Updated By:` and `Last Updated:`.

#### `Status.cs`
- **Lines 9-13 (doc block):** Missing `Last Updated By:`, `Last Updated:`, and `What Was Changed:` fields — only 3 of 6 required fields present.

#### `Group.cs`
- **Lines 9-13 (doc block):** Missing `Last Updated By:`, `Last Updated:`, and `What Was Changed:` fields — only 3 of 6 required fields present.

#### `PerishableBatch.cs`
- **Lines 60-68 (`PerishableBatchVM` doc block):** All 6 fields are present. ✅

---

### 6. Fake Accessor / Test Layer Violations

#### `ReceivingRecordAccessorFake.cs`
- **Fake IDs (lines 40, 52, 64):** Uses IDs `5`, `6`, `7` for fake ReceivingRecordIDs. Per the standard, fake IDs must use the **99100+ range** to avoid collision with real `IDENTITY(10000,1)` IDs. IDs 5, 6, 7 are in violation.
- **PerishableBatchIDs (lines 41, 53, 65):** Uses IDs `10019`, `10002`, `10001`. These are in the real IDENTITY range (10000+), which means they could collide with actual DB records. Fake PerishableBatchIDs should also use the 99100+ range.
- **Lines 12-19 (class doc block):** Uses non-standard field name `Changes:` instead of `What Was Changed:`.
- **Lines 25-33, 101-108, 145-153, 160-167, 190-198, 215-223 (method doc blocks):** All use `Changes:` instead of `What Was Changed:`. Also uses `Last updated by:` (lowercase) instead of `Last Updated By:`.

#### `VolunteerAccessorFake.cs`
- **Fake IDs (lines 34, 40, 46, 50-53):** Uses IDs `0`, `1`, `2`, `100`, `101`, `102`, `103`. IDs 0-2 are below 10000 and valid for fakes, but IDs 100-103 are also below the 99100+ threshold recommended by the standard. However, since these are below 10000, they don't collide with real IDENTITY(10000,1) IDs. The standard says flag IDs in the **10000–99099** range — IDs 100-103 are below 10000, so technically compliant.
- **`_volunteersVM` field (line 23):** Initialized as `null` by default (not instantiated in constructor). `SelectAllVolunteersVM()` on line 257 will throw `NullReferenceException` because it does `[.. _volunteersVM]` on a null list.

#### `BatchAccessorFakes.cs`
- **Fake IDs (lines 30, 43, 57, 69, 82):** Uses PerishableBatchIDs `1`, `2`, `3`, `4`, `5`. These are below 10000, so they don't collide with IDENTITY(10000,1). Technically compliant but inconsistent with the 99100+ recommendation.
- **Lines 12-19 (class doc block):** Uses `<Summary>` (capitalized) instead of `<summary>` (lowercase).
- **Lines 147-154, 163-170, 292-299:** Same `<Summary>` capitalization issue on method doc blocks.

#### `ReceivingRecordTests.cs`
- **Lines 40-41 (doc block for `ReceivingRecordUpdatesProperly`):** `Last updated:` and `Changes:` fields are **blank**. Standard requires all six fields to be filled in.
- **Lines 96-97 (doc block for `ReceivingRecordCanCreate`):** `Last updated:` and `Changes:` fields are **blank**.
- **Lines 179-180 (doc block for `ReceivingRecordCanSelect`):** `Last updated:` and `Changes:` fields are **blank**.
- **Lines 223-224 (doc block for `ReceivingRecordCanRetriveList`):** `Last updated:` and `Changes:` fields are **blank**.
- **Lines 8-15 (class doc block):** Uses non-standard field name `Changes:` instead of `What Was Changed:`.
- **All method doc blocks:** Consistently use `Changes:` instead of `What Was Changed:` and `Last updated by:` (lowercase) instead of `Last Updated By:`.

#### `BatchManagerTests.cs`
- **Lines 14-21 (class doc block):** Summary says "Tests get all batches succeeds" — identical to the first test method's summary. Class summary should describe the test class, not a specific test.
- **Lines 72-79, 97-104, 119-126, 153-160, 187-194, 221-228, 255-262, 289-296, 323-330:** All method doc blocks have identical Summary text "Tests get all batches by type succeeds" regardless of what the test actually does. This is copy-paste documentation that fails to describe each test's purpose.

#### `VolunteerManagerTests.cs`
- No violations detected. Documentation and structure are compliant. ✅

---

### 7. XML Documentation Violations

#### Pervasive: Malformed `</summary>` Tag Placement
Multiple files have a blank line between the last doc field and the closing `/// </summary>` tag, with the closing tag also having incorrect indentation. This pattern appears in:

- **`IReceivingRecordManager.cs`** — Lines 17-18, 28-29, 39-40, 50-51, 70-71
- **`ReceivingRecordManager.cs`** — Lines 20-21, 31-32, 52-53, 82-83, 111-112, 161-162
- **`ReceivingRecordAccessor.cs`** — Lines 23-24, 75-76, 127-128, 238-239
- **`IReceivingRecordAccessor.cs`** — Lines 19-20, 29-30, 39-40, 58-59
- **`ReceivingRecord.cs`** — Line 16 (blank line in doc block)
- **`ReceivingRecordAccessorFake.cs`** — Lines 19-20, 32-33, 108-109, 152-153, 197-198, 222-223

#### Missing Required Fields (fewer than 6 of 6)

- **`Status.cs`** (lines 9-13): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`Group.cs`** (lines 9-13): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`VolunteerManager.cs` `GetAllVolunteerRequestVMs` method** (lines 115-119): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`VolunteerRequestController.cs` `Accept` method** (lines 265-269): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`VolunteerRequestController.cs` `Deny` method** (lines 287-291): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`VolunteerRequestController.cs` `Deactivate` method** (lines 309-313): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`VolunteerRequestController.cs` `Activate` method** (lines 331-335): Missing `Last Updated By:`, `Last Updated:`, `What Was Changed:`.
- **`ReceivingRecordVM` class in `ReceivingRecord.cs`** (line 31): Missing doc block entirely.
- **`ReceivingController.cs`** (line 9): Class-level doc block missing entirely.
- **`ReceivingController.cs`**: **All methods** (constructor, Index, Create GET, Create POST, Edit GET, Edit POST) are missing doc blocks entirely.
- **`ItemController.cs`**: Constructor (line 20), `Details`, `Create` (GET/POST), `Edit` (GET/POST), `Delete` (GET/POST) methods — all missing doc blocks.

#### Blank Fields

- **`ReceivingRecordTests.cs`** — Multiple test methods have blank `Last updated:` and `Changes:` fields (see Section 6).
- **`InventoryController.cs` `Index` method** (line 35): Missing `/// Creator:` field — the doc block starts with `/// Created:` and is also missing the opening `/// <summary>` tag.

#### Non-Standard Field Names

- **`Item.cs`** (line 13): Uses `Updated By:` instead of `Last Updated By:`; uses `Updated On:` instead of `Last Updated:`.
- **All ReceivingRecord-related files by Caspian Wilson**: Many use `Last updated by:` (lowercase) instead of `Last Updated By:` (title case).
- **`IReceivingRecordAccessor.cs`** (lines 18, 28, 38, 57): Uses `What was Changed:` (lowercase 'w') instead of `What Was Changed:`.
- **`ItemAccessor.cs`** (lines 16-23): Uses `<Summary>` (capitalized) instead of `<summary>`.
- **`BatchAccessor.cs`** (lines 22-29, 93-100, 166-173): Uses `<Summary>` (capitalized) tag.
- **`IBatchManager.cs`** (lines 11-18): Uses `<Summary>` (capitalized) tag.
- **`BatchManager.cs`** (lines 14-21, 36-43, 63-70): Uses `<Summary>` (capitalized) tag.
- **`BatchAccessorFakes.cs`** (lines 12-19, 147-154, 163-170, 292-299): Uses `<Summary>` (capitalized) tag.

#### Missing Opening/Closing Tags
- **`InventoryController.cs`** (line 35): Doc block for `Index` method is missing the opening `/// <summary>` tag. The block starts directly with `/// Created:`.

---

### 8. SQL / Stored Procedure Violations

> SQL files were not included in the allowlist and were not audited. No violations to report in this category from the audited files.
>
> However, stored procedure **naming conventions** referenced in the C# code appear to follow the `sp_verb_table_criterion` pattern (e.g., `sp_insert_receivingrecord`, `sp_select_all_receivingrecords`, `sp_update_volunteer`, etc.), which is compliant.

---

### 9. Other Violations (Razor RZ1031, ActivePage, Auth Claims, Theme Persistence, Dead Code, etc.)

#### Dead Code / Commented-Out Code

- **`InventoryController.cs`** (lines 361-388): Contains a large block of **commented-out code** after the class closing brace. This is dead code inside a multi-line `/* */` comment that should be removed.

#### Exception Handling Concerns

- **`ReceivingRecordAccessor.cs` `SelectAllReceivingRecordsVM` method** (line 221): `catch (Exception e) { throw new Exception(); }` — The original exception is **swallowed** and replaced with a bare `new Exception()` that has no message and no inner exception. This is a violation because the exception is effectively hidden.
- **`ItemController.cs`** (lines 46-47, 82): Empty `catch { }` blocks that swallow exceptions silently — violations of the exception handling standard.
- **`ReceivingController.cs`** (lines 46-51, 97, 115): Empty `catch { }` blocks that swallow exceptions silently.
- **`InventoryController.cs`** (lines 193-197, 270): Empty `catch { }` blocks that swallow exceptions silently.

#### `VolunteerRequestController.cs`
- **Line 185:** `catch { /* If it's already a UserID or not found, keep it as is or handle error */ }` — Exception swallowed with only a comment. The error is silently ignored.

#### `Program.cs`
- **Line 125:** `app.UseDeveloperExceptionPage()` called unconditionally (outside the development environment check on line 111). This exposes detailed error pages including stack traces in production, which is a security vulnerability.

#### Domain Object Concern

- **`PerishableBatch.cs` (line 41):** Uses a custom `[FutureDateValidation]` attribute. This is a validation annotation on a domain object — if this attribute contains business logic, it may violate the POCO principle. Unable to verify without seeing the attribute's implementation.

#### `IItemAccessor.cs`
- **Lines 10-19 (class doc block):** Contains **two** `Last Updated:` / `What was Changed:` entries (lines 14-16 and 17-18) without proper separation. The second update entry is appended without a clear "second update" structure, creating ambiguity.

#### `BatchAccessor.cs` `UpdatePerishableBatch` method
- **Lines 301-308 (doc block):** Missing closing `/// </summary>` tag — the doc block is unclosed.

---

## Files With Zero Violations

- `IVolunteerManager.cs` — All 6-field doc blocks present and correctly formatted.
- `IVolunteerAccessor.cs` — All 6-field doc blocks present and correctly formatted.
- `VolunteerAccessor.cs` — All doc blocks present with correct field names and values.
- `VolunteerManagerTests.cs` — Documentation and test structure fully compliant.
- `ReceiverListRowViewModel.cs` — Proper doc block with all 6 fields.
- `BatchViewModels.cs` — Proper doc block with all 6 fields.
- `PerishableBatch.cs` — Documentation compliant (note: `FutureDateValidation` flagged as a concern but not a definitive violation without seeing the attribute source).

---

## Files Not Audited (with reason)

- **Razor views (`Views/Home/Index.cshtml`, `Views/Home/Search.cshtml`, all `Index.cshtml` instances):** The allowlist references these but the actual view files are located in `Views/Pages/` subdirectories (e.g., `~/Views/Pages/ReceivingRecord/ReceivingRecordList.cshtml`, `~/Views/Pages/Batch/Index.cshtml`). Without explicit file paths or a screenshot to identify all instances, these could not be individually audited. Controller-side `ViewData["ActivePage"]` cross-checks were performed and documented above.
- **`_LoginPartial.cshtml`:** Not located in the `Views/Shared/` directory listing. If present, it should be flagged as dead code per the standards.
- **`_Layout.cshtml`:** Not on the allowlist but needed for `ViewData["ActivePage"]` cross-checking. Sidebar nav entries could not be verified against controller values.
- **SQL files in `CommunityDb/`:** Not on the allowlist for this audit.
- **`WpfPresentation/MainWindow.xaml.cs`:** Read during the WPF phase but documentation violations were noted inline in the session summary. The file is very large (~800+ lines) and was audited for architectural patterns rather than line-by-line documentation.
- **`WpfPresentation/Pages/ViewInventory.xaml.cs`:** Read during WPF phase. Contains dynamic UI generation in code-behind which is a design concern but not a hard Gold Standard violation.
- **`WpfPresentation/Pages/*.xaml.cs` (all code-behind files):** Were read and analyzed during the WPF audit phase. Key findings are incorporated into the WPF XAML section. Direct manager instantiation in WPF pages is **not** flagged per the hard rules.
