# .NET 10 Application Diagnosis and Modernization Plan

## Overview

**Target**: Restore reliable request processing and view rendering in the existing .NET 10 ASP.NET Core application, while retaining the modern SDK-style project and compatible package set.
**Scope**: One small ASP.NET Core web project, `CourtOnlineWeek5.csproj`, with controller-based views, Entity Framework services, external API configuration, and custom error handling.

## Tasks

### 01-web-runtime-and-views: Diagnose and fix request processing and view rendering

Investigate the application startup pipeline, dependency injection registrations, controller actions, view model/view alignment, database access, external API calls, and custom error handling. The project already targets `net10.0`, is SDK-style, and has no assessed framework or package compatibility issues, so this task focuses on the runtime failure reported by the user and on modernizing configuration and error handling without discarding the user’s existing controller and DTO changes.

Research should begin with the failing request’s actual exception, the controllers and views used by the default route, the `Middleware` error handler, the EF Core context registration, and the `ApiSettings:BaseUrl` configuration. Ensure development diagnostics are available without exposing detailed exceptions in production, and ensure the route and Razor view conventions match the application’s actual project structure.

**Done when**: The application starts successfully, the default route reaches a controller action and renders its Razor view, the generic error page is replaced by actionable diagnostics during development, runtime failures are addressed at their source, and the project builds without warnings.

---

### 02-full-validation: Validate build, routes, and runtime behavior

Validate the complete .NET 10 project after the runtime fixes. Restore dependencies, build with warnings treated as actionable issues, run available automated tests, and exercise the application’s default route and representative view endpoints using the configured development launch profile. Document any remaining environment-only dependency such as SQL Server or an unavailable external API separately from code defects.

**Done when**: `CourtOnlineWeek5.csproj` builds successfully with no errors or warnings, tests pass or are reported as unavailable, the application responds successfully for the default view route, and any remaining external-service/database prerequisites are clearly identified.
