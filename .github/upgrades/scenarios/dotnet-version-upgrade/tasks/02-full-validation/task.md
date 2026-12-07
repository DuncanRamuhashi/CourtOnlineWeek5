# 02-full-validation: Validate build, routes, and runtime behavior

Validate the complete .NET 10 project after the runtime fixes. Restore dependencies, build with warnings treated as actionable issues, run available automated tests, and exercise the application’s default route and representative view endpoints using the configured development launch profile. Document any remaining environment-only dependency such as SQL Server or an unavailable external API separately from code defects.

## Research findings

- The solution contains one SDK-style ASP.NET Core project: `CourtOnlineWeek5.csproj`, targeting `net10.0`.
- The project has no test project in the assessment; tests will be reported as unavailable rather than treated as a code failure.
- `Properties/launchSettings.json` defines Development HTTP at port 5125 and HTTPS at port 7190.
- The default route is `/`, mapped to `HomeController.Index`, which queries the configured SQL Server database before rendering `Views/Home/Index.cshtml`.
- Runtime smoke testing is valid in this environment because the configured LocalDB/SQL Server database is reachable; the application logs showed successful EF Core queries.

**Done when**: `CourtOnlineWeek5.csproj` builds successfully with no errors or warnings, tests pass or are reported as unavailable, the application responds successfully for the default view route, and any remaining external-service/database prerequisites are clearly identified.
