# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [CourtOnlineWeek5.csproj](#courtonlineweek5csproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | 0 require upgrade |
| Total NuGet Packages | 47 | All compatible |
| Total Code Files | 67 |  |
| Total Code Files with Incidents | 0 |  |
| Total Lines of Code | 9481 |  |
| Total Number of Issues | 0 |  |
| Estimated LOC to modify | 0+ | at least 0,0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | net10.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 47 | 100,0% |
| ⚠️ Incompatible | 0 | 0,0% |
| 🔄 Upgrade Recommended | 0 | 0,0% |
| ***Total NuGet Packages*** | ***47*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Azure.Core | 1.50.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Azure.Identity | 1.17.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Humanizer.Core | 2.14.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 8.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Build.Framework | 18.0.2 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Analyzers | 3.11.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Common | 5.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp | 5.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp.Workspaces | 5.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Workspaces.Common | 5.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Workspaces.MSBuild | 5.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Data.SqlClient | 6.1.7 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Data.SqlClient.SNI.runtime | 6.0.3 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Abstractions | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Analyzers | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Design | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Relational | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Extensions.DependencyModel | 10.0.14 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Identity.Client | 4.84.2 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Identity.Client.Broker | 4.84.2 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Identity.Client.Extensions.Msal | 4.78.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.Identity.Client.NativeInterop | 0.20.6 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.Abstractions | 8.14.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.Logging | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.IdentityModel.Tokens | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.SqlServer.Server | 1.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Microsoft.VisualStudio.SolutionPersistence | 1.0.52 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Mono.TextTemplating | 3.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.4 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.ClientModel | 1.8.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.CodeDom | 6.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition.AttributedModel | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition.Convention | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition.Hosting | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition.Runtime | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Composition.TypedParts | 9.0.0 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Configuration.ConfigurationManager | 9.0.11 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.IdentityModel.Tokens.Jwt | 7.7.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Memory.Data | 8.0.1 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Security.Cryptography.Pkcs | 9.0.21 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |
| System.Security.Cryptography.ProtectedData | 9.0.11 |  | [CourtOnlineWeek5.csproj](#courtonlineweek5csproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;CourtOnlineWeek5.csproj</b><br/><small>net10.0</small>"]
    click P1 "#courtonlineweek5csproj"

```

## Project Details

<a id="courtonlineweek5csproj"></a>
### CourtOnlineWeek5.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 69
- **Lines of Code**: 9481
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["CourtOnlineWeek5.csproj"]
        MAIN["<b>📦&nbsp;CourtOnlineWeek5.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#courtonlineweek5csproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

