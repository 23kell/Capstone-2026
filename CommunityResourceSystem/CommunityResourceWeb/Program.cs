// Creator:        Edward McKeown
// Created:        03/09/2026
// Summary:        Application entry point for the CRS ASP.NET Core MVC web application.
//                 Configures cookie-based authentication using the CRS UserManager/UserAccessor
//                 (ADO.NET / SQL Server) instead of ASP.NET Core Identity. The cookie auth
//                 scheme mirrors the WPF redirect-after-login pattern: protected actions
//                 automatically append ?returnUrl=... and the AccountController honors it
//                 after a successful CRS login. Also wires up DI registrations for every
//                 logic-layer manager used by the controllers, plus session middleware,
//                 HTTPS redirection, the standard MVC routing pipeline, and Razor Pages
//                 endpoints.
// Last Updated By: Edward McKeown
// Last Updated:    03/09/2026
// What Was Changed: Replaced ASP.NET Core Identity with CRS cookie auth. Added session
//                   middleware. Registered IUserManager, IWalkInPeriodManager, and
//                   IServiceProviderManager for DI. Added UseAuthentication() to pipeline.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:    04/23/2026
// What Was Changed: Added DI registrations for IRequestSignUpManager, IRequestDecisionManager,
//                   IVolunteerTaskManager, IAppointmentManager, and IUserTaskPreferenceManager
//                   to support the My Requests, Volunteer Sign-Up, Volunteer Request
//                   Decisions, Schedule Appointment, Volunteer Task, My Appointments, and
//                   Set Preferred Types of Tasks features.
// Last Updated By: Edward McKeown
// Last Updated:    04/30/2026
// What Was Changed: Refreshed header summary block to reflect the ~50 manager registrations
//                   that have accumulated since the original 03/09 commit and to credit
//                   Mouftaou's 04/22 - 04/23 additions in the change history.

using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;

namespace CommunityResourceWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ── MVC + Razor Pages ─────────────────────────────────────────────
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            // ── Session (used for optional UserVM caching) ────────────────────
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(8);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // ── CRS Cookie Authentication ─────────────────────────────────────
            //   Mirrors the WPF redirect-after-login pattern:
            //   [Authorize] on a controller action → redirect to /Account/Login?returnUrl=...
            //   After successful login → AccountController redirects back to returnUrl.
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.SlidingExpiration = true;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                });

            // ── CRS Logic Layer Services ──────────────────────────────────────
            builder.Services.AddScoped<IUserManager, UserManager>();
            builder.Services.AddScoped<IServiceProviderManager, ServiceProviderManager>();
            builder.Services.AddScoped<IWalkInPeriodManager, WalkInPeriodManager>();
            builder.Services.AddScoped<IAppointmentServiceManager, AppointmentServiceManager>();
            builder.Services.AddScoped<IItemLocationManager, ItemLocationManager>();
            builder.Services.AddScoped<IItemLocationTypeManager, ItemLocationTypeManager>();
            builder.Services.AddScoped<IPerishableLocationManager, PerishableLocationManager>();
            builder.Services.AddScoped<IPerishableLocationTypeManager, PerishableLocationTypeManager>();
            builder.Services.AddScoped<IRoleManager, RoleManager>();
            builder.Services.AddScoped<IDependencyGroupManager, DependencyGroupManager>();
            builder.Services.AddScoped<IVolunteerManager, VolunteerManager>();
            builder.Services.AddScoped<IRequestManager, RequestManager>();
            builder.Services.AddScoped<IServiceListManager, ServiceListManager>();
            builder.Services.AddScoped<IMeetingManager, MeetingManager>();
            builder.Services.AddScoped<ISponsorManager, SponsorManager>();
            builder.Services.AddScoped<IReferralManager, ReferralManager>();
            builder.Services.AddScoped<IAnnouncementSubscriptionManager, AnnouncementSubscriptionManager>();
            builder.Services.AddScoped<IResourceUpdateManager, ResourceUpdateManager>();
            builder.Services.AddScoped<IEventManager, EventManager>();
            builder.Services.AddScoped<IShipmentManager, ShipmentManager>();
            builder.Services.AddScoped<IDonationRequestManager, DonationRequestManager>();
            builder.Services.AddScoped<IShipperManager, ShipperManager>();
            builder.Services.AddScoped<IUserSettingsManager, UserSettingsManager>();
            builder.Services.AddScoped<IItemManager, ItemManager>();
            builder.Services.AddScoped<IVehicleManager, VehicleManager>();
            builder.Services.AddScoped<IPostManager, PostManager>();
            builder.Services.AddScoped<IDonationManager, DonationManager>();
            builder.Services.AddScoped<IRestrictedUserManager, RestrictedUserManager>();
            builder.Services.AddScoped<IReceivingRecordManager, ReceivingRecordManager>();
            builder.Services.AddScoped<IDonationCheckInManager, DonationCheckInManager>();
            builder.Services.AddScoped<INotificationManager, NotificationManager>();
            builder.Services.AddScoped<IBatchManager, BatchManager>();
            builder.Services.AddScoped<IDonationDropOffTimeManager, DonationDropOffTimeManager>();
            builder.Services.AddScoped<IShipToManager, ShipToManager>();
            builder.Services.AddScoped<IWasteLogManager, WasteLogManager>();
            builder.Services.AddScoped<ISectionUserManager, SectionUserManager>();
            builder.Services.AddScoped<ISectionManager, SectionManager>();
            builder.Services.AddScoped<ICourseManager, CourseManager>();
            builder.Services.AddScoped<ISectionUserRecordManager, SectionUserRecordManager>();
            builder.Services.AddScoped<IProviderRestrictionManager, ProviderRestrictionManager>();
            builder.Services.AddScoped<IServiceReferralCaseManager, ServiceReferralCaseManager>();
            builder.Services.AddScoped<IServiceProviderApplicationManager, ServiceProviderApplicationManager>();
            builder.Services.AddScoped<ISupportTicketManager, SupportTicketManager>();
            builder.Services.AddScoped<IPasswordResetTokenManager>(sp =>
                new PasswordResetTokenManager(sp.GetRequiredService<IConfiguration>()));
            builder.Services.AddScoped<ICoordinatorGroupManager, CoordinatorGroupManager>();
            builder.Services.AddScoped<IAnnouncementManager, AnnouncementManager>();

            // ── Mouftaou Orou Dramani — 04/22/2026 ────────────────────────────
            // My Requests (CRS-SR-04), Volunteer Sign-Up, Volunteer Request
            // Decisions, Schedule Appointment, and Volunteer Task features.
            builder.Services.AddScoped<IRequestSignUpManager, RequestSignUpManager>();
            builder.Services.AddScoped<IRequestDecisionManager, RequestDecisionManager>();
            // View Upcoming Tasks (CRS-VT-81), Filter By Type (CRS-VT-23),
            // and View Task Requirements (CRS-VT-24)
            builder.Services.AddScoped<IVolunteerTaskManager, VolunteerTaskManager>();
            // ── Mouftaou Orou Dramani — 04/23/2026 ────────────────────────────
            // My Appointments: Cancel (SR-UC-22) + View Upcoming (SR-UC-23)
            builder.Services.AddScoped<IAppointmentManager, AppointmentManager>();
            // Set Preferred Types of Tasks (CRS-VT-86)
            builder.Services.AddScoped<IUserTaskPreferenceManager, UserTaskPreferenceManager>();

            // ─────────────────────────────────────────────────────────────────
            var app = builder.Build();

            // ── HTTP Pipeline ─────────────────────────────────────────────────
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            // UseAuthentication MUST come before UseAuthorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}