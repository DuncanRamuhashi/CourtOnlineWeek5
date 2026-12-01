# 01-web-runtime-and-views: Diagnose and fix request processing and view rendering

Investigate the application startup pipeline, dependency injection registrations, controller actions, view model/view alignment, database access, external API calls, and custom error handling. The project already targets `net10.0`, is SDK-style, and has no assessed framework or package compatibility issues, so this task focuses on the runtime failure reported by the user and on modernizing configuration and error handling without discarding the user’s existing controller and DTO changes.

## Research findings

- `CourtOnlineWeek5.csproj` is SDK-style and targets `net10.0`; EF Core SQL Server and design packages are already version 10.0.14.
- The default route is `{controller=Home}/{action=Index}/{id?}` and `Views/_ViewImports.cshtml` enables built-in MVC TagHelpers, so controller-based Razor view discovery is configured correctly.
- `HomeController.Index` and five data controllers resolve `CourtCaseDatabaseContext` from `HttpContext.RequestServices`.
- `Program.cs` has the `AddDbContext<CourtCaseDatabaseContext>` registration commented out. This causes `GetRequiredService<CourtCaseDatabaseContext>()` to throw at runtime before `Views/Home/Index.cshtml` can render; `ErrorHandler` then hides the exception behind the generic 500 response.
- The SQL Server connection string exists at `ConnectionStrings:DefaultConnection` and can be registered through `UseSqlServer`.
- The named `CourtOnlineAPI` client uses `ApiSettings:BaseUrl` (`https://localhost:7221/`), but the default Home view only needs the EF context. External API availability should not prevent the application from starting.
- `Middleware/ErrorHandler.cs` is a static action wrapper, not ASP.NET Core middleware. It currently writes only `ex.Message` to the console and always returns the same generic `ObjectResult`, making development diagnosis difficult.
- No test project was found by the initial project assessment, and the assessment reported zero framework/package/API issues.

## Scope inventory

- **Project**: `CourtOnlineWeek5.csproj` only.
- **Distinct concerns**: EF Core dependency injection/configuration; development/production exception handling; controller DI modernization; default route/view smoke validation.
- **Primary files**: `Program.cs`, `Middleware/ErrorHandler.cs`, `Controllers/HomeController.cs`, `Controllers/DefendantsController.cs`, `Controllers/CourtsController.cs`, `Controllers/JudgesController.cs`, `Controllers/OriginalCasesController.cs`, and `Controllers/ProsecutorsController.cs`.
- **View files checked**: `Views/_ViewImports.cshtml`, `Views/_ViewStart.cshtml`, `Views/Home/Index.cshtml`, and `Views/Shared/_Layout.cshtml`; the MVC view conventions and TagHelpers are present.
- **Assessment result**: net10.0, SDK-style, 47 compatible packages, zero assessed issues; no upgrade or package replacement is required.

**Done when**: The application starts successfully, the default route reaches a controller action and renders its Razor view, the generic error page is replaced by actionable diagnostics during development, runtime failures are addressed at their source, and the project builds without warnings.
