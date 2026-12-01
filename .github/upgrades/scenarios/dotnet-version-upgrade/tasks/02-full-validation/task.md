# 02-full-validation: Validate build, routes, and runtime behavior

Validate the complete .NET 10 project after the runtime fixes. Restore dependencies, build with warnings treated as actionable issues, run available automated tests, and exercise the application’s default route and representative view endpoints using the configured development launch profile. Document any remaining environment-only dependency such as SQL Server or an unavailable external API separately from code defects.

**Done when**: `CourtOnlineWeek5.csproj` builds successfully with no errors or warnings, tests pass or are reported as unavailable, the application responds successfully for the default view route, and any remaining external-service/database prerequisites are clearly identified.
