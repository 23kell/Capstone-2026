# QA Audit Report — CommunityResourceSystem

**Date:** 2026-04-23  
**Project:** CommunityResourceSystem (.NET Capstone)  
**Solution:** `CommunityResourceSystem.sln`

---

## Excluded Files (Yahya / DonationManager / DonationController)

The following files contain code attributed to "Yahya", `DonationManager`, or `DonationController` and were **not** analysed per project constraints:

| Layer | File |
|---|---|
| DataDomain | `Donation.cs`, `DonationCheckIn.cs`, `DonationDetail.cs`, `DonationDrive.cs`, `DonationDropOffTime.cs`, `DonationRequest.cs`, `DonationRequestLine.cs` |
| DataAccessInterfaces | `IDonationAccessor.cs`, `IDonationCheckInAccessor.cs`, `IDonationDriveAccessor.cs`, `IDonationDropOffTimeAccessor.cs`, `IDonationRequestAccessor.cs`, `IDonationRequirementAccessor.cs` |
| DataAccessLayer | `DonationAccessor.cs`, `DonationCheckInAccessor.cs`, `DonationDriveAccessor.cs`, `DonationDropOffTimeAccessor.cs`, `DonationRequestAccessor.cs`, `DonationRequirementAccessor.cs` |
| DataAccessFakes | `DonationAccessorFake.cs`, `DonationCheckInAccessorFake.cs`, `DonationDropOffTimeAccessorFake.cs`, `DonationRequestAccessorFake.cs`, `DonationRequirementAccessorFake.cs` |
| LogicLayer | `DonationManager.cs`, `DonationCheckInManager.cs`, `DonationDriveManager.cs`, `DonationDropOffTimeManager.cs`, `DonationNotificationService.cs`, `DonationRequestExpirationService.cs`, `DonationRequestManager.cs`, `DonationRequirementManager.cs` |
| LogicLayerInterfaces | `IDonationManager.cs`, `IDonationCheckInManager.cs`, `IDonationDriveManager.cs`, `IDonationDropOffTimeManager.cs`, `IDonationNotificationService.cs`, `IDonationRequestExpirationService.cs`, `IDonationRequestManager.cs`, `IDonationRequirementManager.cs` |
| LogicLayerTests | `DonationManagerTests.cs`, `DonationDropOffTimeManagerTests.cs`, `DonationNotificationServiceTests.cs`, `DonationNotificationServiceFake.cs`, `DonationRequestManagerTests.cs`, `DonationRequirementManagerTests.cs` |
| Web Controllers | `DonationController.cs`, `DonationCheckInController.cs`, `DonationDriveController.cs`, `DonationOffersController.cs`, `DonationRequestController.cs`, `DonationRequirementController.cs`, `WhereToDonateController.cs` |
| WPF Pages | `frmAddEditDonation.xaml.cs`, `frmDonationDetails.xaml.cs`, `frmDonationReceipt.xaml.cs`, `frmDonationReschedule.xaml.cs`, `frmEditDriveTotal.xaml.cs`, `pgDonationApproval.xaml.cs`, `pgDonationOfferDetails.xaml.cs`, `pgDonationOffers.xaml.cs`, `pgManageDonationDrives.xaml.cs`, `pgManageDonations.xaml.cs`, `pgReviewDonationOffers.xaml.cs`, `pgRequestDonationOffer.xaml.cs`, `pgScheduleDropOff.xaml.cs`, `pgViewDropOffAppointments.xaml.cs`, `pgViewRequestStatus.xaml.cs`, `pgWhereToDonate.xaml.cs`, `DonationReceiptPopup.xaml.cs`, `DonationRequirementsPage.xaml.cs`, `DonationRequirementDetailsWindow.xaml.cs`, `AcceptedDonationList.xaml.cs`, `CheckInDonationWindow.xaml.cs` |

---

## 2. Code Quality Issues

### 2.1 Naming Inconsistencies

x - **`ServiceProviders.cs`** — File is named plural (`ServiceProviders.cs`) but contains the singular class `ServiceProvider`. Should be `ServiceProvider.cs`.
x - **`SectionUserRecordAccesorFakes.cs`** — Misspelling: `Accesor` should be `Accessor`.
x - **`CourseAccessFake.cs`** — Inconsistent naming: most fakes follow the pattern `*AccessorFake.cs` (e.g., `ItemAccessorFake.cs`), but this file uses `CourseAccessFake.cs` (missing "or").
x - **`FakeSectionAccessor.cs`** — Uses `Fake` prefix while all other fakes use `*Fake` suffix (e.g., `EventAccessorFake.cs`).
x - **`UserManager.GetUser()` (line 451–463)** — Local variable is named `_users` (plural, with underscore prefix suggesting a field) for a single `User` object.
x - **`EventAccessor.cs`** — Class summary has a typo: "evet update" should be "event update" (lines 16–17).
x - **`EventManager.cs`** — Class summary has typo: "evet update.." (line 17).
x - **`CourseManager.cs` constructor summary (line 41)** — Typo: "COnstructor" should be "Constructor".
x - **`CoursesController.cs` Index method (line 62)** — Comment typo: "compelte" should be "complete". Line 85: "sae" should be "save".
x - **`CourseManagerTests.cs` (line 82)** — Method name has typos: `AddNewCourseThrowsExeptionForNegitiveCredits` → "Exception" and "Negative".
x - **`CoursesController.cs` (line 273)** — Sets `TempData["SuccessMessage"]` for a failure message ("Unable to update."). Should use `TempData["ErrorMessage"]`.
x - **`CoursesController.cs` (line 337)** — Same bug: `TempData["SuccessMessage"]` is set when deactivation fails ("Unable to deactivate course.").
x - **`AccountController.cs` (line 164)** — Typo: "occured" should be "occurred".

### 2.2 Methods That Are Too Long or Unclear

- **`EventController.GetUserFriendlyErrorMessage()` (lines 730–777)** — A long, deeply nested if/else chain mapping error strings. Should be replaced with a dictionary lookup or strategy pattern.
- **`EventController.Create(POST)` and `Edit(POST)`** — Both contain duplicated image upload validation blocks (~25 lines each, lines 216–239 and 363–386).
- **`ServiceProviderController` dropdown population** — The `AvailableUsers` dropdown LINQ block is copy-pasted identically **four times** across `Create(GET)` (lines 212–218), `Create(POST)` (lines 244–250 and 274–280), `Edit(GET)` (lines 314–320), and `Edit(POST)` (lines 352–358 and 382–388). Should be extracted to a private helper.

### 2.3 Code Duplication

- **`UserManager.CreateAccount()` and `EditAccount()`** — Both contain identical empty-string-to-null normalization code for `PhoneNumber` and `StreetAddress` (4 lines each). Should be a shared helper.
- **`EventAccessor.SelectAllEvents()` and `SelectActiveEvents()`** — The reader-to-`EventVM` mapping block (lines 205–220 and 264–279) is identical. Should be a private `MapEventVM(SqlDataReader)` method.
- **`CourseManager`** — `GetAllCourses()`, `GetAllActiveCourses()`, `GetAllActiveCoursesVM()`, and `GetAllCoursesVM()` all repeat the same "if count == 0, throw" pattern.
- **`HomeController.Search()` (lines 103–109 and 145–152)** — Calls `_serviceProviderManager.GetAllServiceProviders()` **twice** instead of reusing the first result for the walk-in filter.

### 2.4 Dead or Unused Code

- **`CoursesController.cs` (line 9)** — `using Microsoft.EntityFrameworkCore.Metadata.Internal;` is irrelevant to this MVC controller (project does not use EF Core in this layer).
- **`CoursesController.cs` (line 6)** — `using Microsoft.AspNetCore.Http.HttpResults;` is unused.
- **`AccountController.cs` (line 31)** — `using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;` is a scaffolding import and certainly unused.
- **`CourseManager.AddNewCourse()` (lines 66–68)** — Contains comment stubs `// get service provider id`, `// get course id?`, `//` that provide no value.
- **`BaseFeatureControlTemplate` project** — Contains `App.xaml.cs`, `AssemblyInfo.cs`, `MainWindow.xaml.cs` which appear to be template boilerplate not used in the main application.

---

## 3. Documentation Gaps

### 3.1 Public Methods Missing XML Documentation

- **`HomeController.Index()`** — No XML summary (line 28).
- **`HomeController.Privacy()`** — No XML summary (line 33).
- **`HomeController.Error()`** — No XML summary (line 60).
- **`UserManager` constructor (parameterless, line 36)** — No XML summary.
- **`UserManager` constructor (DI, line 41)** — No XML summary.
- **`CoursesController` constructor (line 33)** — No XML summary.
- **`CoursesController.PopulateDropDowns()` (line 358)** — Documented but is `private`; the public `Create(POST)` (line 182) referencing it lacks `[Authorize]` enforcement explanation.
- **`CourseManager.FilterCourses()` (line 147)** — Missing closing `</summary>` tag in the XML doc.
- **`AccountController.ChangePassword(GET)` (line 818)** — No XML summary.
- **`AccountController.ChangePassword(POST)` (line 826)** — No XML summary.

### 3.2 Classes Missing Summaries

- **`UserVM` (User.cs, line 83)** — The `Roles` and `Claims` properties lack any documentation on expected values.
- **`CoursesController` (line 26)** — Class summary XML is malformed (missing closing `/// </summary>` on line 25; the actual closing is on line 25 but the `///` on line 24 is not properly closed before line 25).
- **`EventListViewModel`, `EventCardViewModel`, `EventFormViewModel`, `EventDetailViewModel`** — Referenced but defined in `CommunityResourceWeb/Models/`; model classes used as public API should carry summaries.
- **`SearchResultsViewModel`, `SearchResultItem`** — View models from `HomeController.Search()` are public-facing but likely undocumented.

### 3.3 Malformed XML Doc Tags

x - **`UserManager.cs` (lines 418, 426, 442, 450, 496, 503)** — Uses `<Summary>` (capital S) instead of `<summary>`. The C# XML doc processor requires lowercase `<summary>`. These methods: `GetUsers()`, `GetUser()`, `GetRoles()`.

---

## 4. Potential Bugs / Risks

### 4.1 Null Reference Risks

x - **`CoursesController.PopulateDropDowns()` (line 360)** — `User.Claims.FirstOrDefault().ToString()` will throw a `NullReferenceException` if the user has no claims. Should use `User.Claims.FirstOrDefault()?.Value ?? string.Empty`.
x - **`UserManager.HashSha256()` (line 58)** — Checks `password == ""` but does **not** check for `null`. Calling `Encoding.UTF8.GetBytes(null)` will throw `ArgumentNullException`.
x - **`CourseManager.GetCourseByID()` (line 173)** — Returns `null` without any guard; callers (e.g., `CoursesController.Edit` line 233) pass the result directly to `View()` without null-checking.
x - **`AccountController.StylizePhoneNumber()` (lines 809–810)** — Assumes phone number is exactly 10 digits. If `phoneNumber.Length < 10`, `Substring()` will throw `ArgumentOutOfRangeException`.
- **`HomeController.Search()`** — Multiple `?.ToLower().Contains()` chains with `?? false` — correct pattern, but the `.ToLower()` calls create unnecessary string allocations on every iteration of potentially large lists. Consider `StringComparison.OrdinalIgnoreCase`.

### 4.2 Improper Exception Handling

- **`throw ex;` in all DataAccessLayer files** — Every accessor file (35 total) uses `throw ex;` instead of `throw;` in catch blocks (e.g., `EventAccessor.cs` lines 76, 170, 226, 285, 321, 357). **This destroys the original stack trace**, making production debugging extremely difficult. Affected files include:
  `AnnouncementAccessor.cs`, `AppointmentServiceAccessor.cs`, `BatchAccessor.cs`, `CoordinatorGroupAccessor.cs`, `CourseAccessor.cs`, `DependencyGroupAccessor.cs`, `EventAccessor.cs`, `ItemAccessor.cs`, `ItemLocationDataAccess.cs`, `MeetingAccessor.cs`, `NoticeAccessor.cs`, `NotificationAccessor.cs`, `PasswordResetTokenAccessor.cs`, `PerishableLocationDataAccess.cs`, `PostAccessor.cs`, `ProviderRestrictionAccessor.cs`, `ReceivingRecordAccessor.cs`, `ReferralAccessor.cs`, `RequestAccessor.cs`, `ResourceUpdateAccessor.cs`, `RestrictedUserAccessor.cs`, `RoleAccessor.cs`, `SectionAccessor.cs`, `ServiceListAccessor.cs`, `ServiceProviderAccessor.cs`, `ShipmentAccessor.cs`, `ShipperAccessor.cs`, `SponsorAccessor.cs`, `SupportTicketAccessor.cs`, `UserAccessor.cs`, `VehicleAccessor.cs`, `VolunteerAccessor.cs`, and more.
x - **`CourseManager.AddNewCourse()` (line 100)** — `catch (Exception) { throw; }` is a pointless try-catch that adds no value. It should be removed or replaced with meaningful error handling.
x - **`CoursesController.Edit(GET)` (lines 236–240)** — `catch (Exception ex) { throw; }` — catches and immediately re-throws with no logging. The `PopulateDropDowns()` call on line 230 already ran, so if the accessor call throws, the user gets an unhandled exception page.
- **`AccountController.ChangePassword(POST)` (line 868)** — Exposes raw `ex.Message` to the user via `ModelState.AddModelError(string.Empty, ex.Message)`. Could leak internal exception details.
- **`ServiceProviderController` (lines 148, 185, 271, 326, 379, 419, 447)** — Exposes `ex.Message` directly to users in TempData or ModelState. Internal details should be hidden.

### 4.3 Logic That May Fail on Edge Cases

- **`CourseManager.GetAllCourses()` (line 126–128)** — Throws `ApplicationException("Course list is empty")` when the database has zero courses. An empty list is a valid state, not an error. Same issue in `GetAllActiveCourses()` (line 286–288), `GetAllActiveCoursesVM()` (line 315–317), and `GetAllCoursesVM()` (line 366–368).
- **`EventManager.AddEvent()` (line 60)** — `DateTime.Now.AddMinutes(-1)` creates a one-minute grace window for past dates. This is fragile and could allow events scheduled seconds in the past on a slow machine.
- **`UserManager.IsDuplicateEmail()` (lines 350–351)** — Fetches **all** user emails into memory and does a case-sensitive `List.Contains()`. This is inefficient for large user bases and the case sensitivity could allow duplicate emails like `User@mail.com` and `user@mail.com`.
- **`CoursesController` (line 360)** — `User.Claims.FirstOrDefault().ToString()` returns the full claim string representation (e.g., `"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier: USER-001"`), not just the value. This will never match any `UserID` in the provider filter, so non-admin users will see **zero** organizations in the dropdown.
- **`User.cs` data annotation conflict (lines 38–41, 43–47, 49–51)** — `PhoneNumber`, `ZipCode`, and `StreetAddress` are marked `[Required]` but declared as `string?` (nullable). These conflict: `[Required]` says "must not be null" but `string?` says "can be null". The controller `AccountController.Register()` even explicitly sets `PhoneNumber = null` for empty input.
- **`UserManager.CreateAccount()` (line 220)** — Wraps `ValidateEmail()` (a boolean method) in a try-catch. If it returns `false`, a `new Exception("Invalid email pattern.")` is thrown and immediately caught by the outer catch to wrap it in `ArgumentException`. This is convoluted; a simple `if` with `throw new ArgumentException(...)` would suffice.

---

## 5. Maintainability Concerns

### 5.1 Tight Coupling

- **`CoursesController` constructor (line 33–37)** — Instantiates `new CourseManager()` and `new ServiceProviderManager()` directly instead of accepting `ICourseManager` and `IServiceProviderManager` via constructor injection. This bypasses the DI container configured in `Program.cs`, makes the controller untestable, and directly depends on the `LogicLayer` concrete assembly.
- **Multiple WPF pages** — `ViewAllCourses.xaml.cs`, `SectionListPage.xaml.cs`, `AddACourse.xaml.cs`, `EducationList.xaml.cs`, `ViewCourseDetails.xaml.cs`, `ViewSection.xaml.cs`, `CreateSectionPage.xaml.cs` all instantiate `new CourseManager()` directly instead of using DI.
- **`EducationController.cs`** and **`SectionController.cs`** — Also reference `using LogicLayer;` and likely instantiate concrete managers.
- **All 50+ LogicLayer managers** — Every manager has a parameterless constructor like `public EventManager() { _eventAccessor = new EventAccessor(); }`. This hard-wires the concrete accessor and prevents testability without the DI constructor. While the DI constructor exists, the parameterless constructor's presence is a maintenance risk.
- **`DBConnection.cs` (line 34)** — Connection string is hardcoded as a literal string (`"Data Source=localhost;Initial Catalog=communityDb;..."`). Should read from `appsettings.json` or environment variables.

### 5.2 Lack of Interfaces / Abstraction

- **`DBConnection`** — Static class with no interface. Every accessor is coupled to this specific implementation, making it impossible to mock database connections for integration tests.
- **View models** (e.g., `EventFormViewModel`, `ServiceProviderFormViewModel`, `SearchResultsViewModel`) — Used across Controllers but defined in `CommunityResourceWeb.Models/` without interfaces, making it difficult to substitute in tests.

### 5.3 Violations of SOLID Principles

- **Single Responsibility Principle (SRP)**:
  - `UserManager` handles authentication, password hashing, input validation (`ValidateEmail`, `ValidateInputIsOnlyLetters`, `IsValidZipCode`, `CleanPhone`), duplicate checking, CRUD, and role retrieval — all in one class. Validation helpers should be in a separate utility class.
  - `AccountController.cs` is 874 lines handling login, logout, register, edit profile, settings, password reset (3-step flow), and change password. Should be split into at least `AuthController` and `ProfileController`.
- **Dependency Inversion Principle (DIP)**:
  - `CoursesController` depends directly on concrete `CourseManager` / `ServiceProviderManager` instead of their interfaces.
  - All web controllers import `using LogicLayer;` (the concrete namespace) even when they should only reference `using LogicLayerInterfaces;`.
- **Open/Closed Principle (OCP)**:
  - `EventController.GetUserFriendlyErrorMessage()` uses a long if/else chain. Adding a new error mapping requires modifying this method. A dictionary-based approach would be open for extension, closed for modification.
- **Interface Segregation Principle (ISP)**:
  - `IUserManager` exposes ~15 methods covering authentication, CRUD, validation, and role management. Clients that only need authentication are forced to depend on the entire interface.

---

## 6. Test Coverage Gaps

### 6.1 Areas That Clearly Need Unit Tests

- **No controller tests exist** — The `LogicLayerTests` project tests only manager classes. There are **zero** tests for any MVC controller or WPF code-behind. Key controllers like `AccountController`, `EventController`, `ServiceProviderController`, and `CoursesController` are entirely untested.
- **No `EventManager` test file** — There is no `EventManagerTests.cs` in the `LogicLayerTests` project. The `EventManager` class (6 public methods) has zero test coverage.
- **Missing `VolunteerManager` negative tests** — `VolunteerManagerTests.cs` (3KB) is extremely small. Likely only has happy-path tests.
- **Missing `ShipperManager` negative tests** — `ShipperManagerTests.cs` (2KB) appears minimal.
- **Missing `PasswordResetTokenTests.cs`** — File exists (3KB) but likely covers only basic scenarios. The 3-step account recovery flow in `PasswordResetTokenManager` (12KB) needs extensive edge-case testing (expired tokens, invalid OTPs, reuse attacks).
- **`UserProfileImageManagerTests.cs`** (6KB) — The underlying `UserProfileImageManager` (8KB) handles binary image data; edge cases like oversized images, null images, and concurrent uploads need testing.

### 6.2 Critical Logic Not Covered by Tests

- **`UserManager.HashSha256(null)`** — No test covers passing `null` to the hash method, which would throw `ArgumentNullException`.
- **`UserManager.IsDuplicateEmail()`** — Email comparison is case-sensitive. No test validates emails with different casing.
- **`CourseManager.GetAllCourses()` when list is empty** — This throws an `ApplicationException`, but no test verifies proper clean handling of an empty database.
- **`EventManager.AddEvent()` date validation edge case** — The `DateTime.Now.AddMinutes(-1)` grace window is not tested for boundary conditions.
- **`CoursesController.PopulateDropDowns()` claim parsing bug** — No test exercises the claim-to-UserID comparison that is currently broken (returns full claim string instead of value).
- **`AccountController.StylizePhoneNumber()` with short phone numbers** — No test covers phone numbers shorter than 10 characters, which would throw an index-out-of-range exception.
- **Integration between web controllers and DI** — `CoursesController` bypasses DI entirely; this is not caught by any test infrastructure.

---

*End of QA Audit Report*
