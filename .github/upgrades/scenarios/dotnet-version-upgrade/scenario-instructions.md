# .NET 10 Application Diagnosis and Modernization

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0 (preserve; do not move to .NET 11 Preview)
- **Primary Goal**: Diagnose the generic request-processing error, restore view rendering, and modernize the application safely.

### Technical Preferences
- **Data access modernization**: Replace direct database access with API calls for the CourtOnlineWeek5 project; include this scope in the resumed modernization workflow.

## Source Control
- **Source Branch**: master
- **Working Branch**: upgrade-dotnet-10
- **Pending Changes**: Committed before starting the workflow
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## Strategy
**Selected**: All-At-Once
**Rationale**: One SDK-style ASP.NET Core project already targets net10.0 and the assessment found no framework, package, or API compatibility issues. The work is a focused runtime and view-pipeline remediation.

### Execution Constraints
- Preserve net10.0; do not target the .NET 11 Preview merely to address the runtime error.
- Keep the existing user changes and diagnose their actual runtime failure before replacing code.
- Validate the full project after the runtime fix and treat warnings as actionable issues.
- Use development-only detailed diagnostics and keep production error responses safe.
