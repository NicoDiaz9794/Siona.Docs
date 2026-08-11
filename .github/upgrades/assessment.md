# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Siona.Docs\Siona.Docs.csproj](#sionadocssionadocscsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 11 | 2 need upgrade |
| Total Code Files | 7 |  |
| Total Code Files with Incidents | 2 |  |
| Total Lines of Code | 699 |  |
| Total Number of Issues | 5 |  |
| Estimated LOC to modify | 1+ | at least 0,1% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [Siona.Docs\Siona.Docs.csproj](#sionadocssionadocscsproj) | net8.0 | 🟢 Low | 2 | 1 | 1+ | AzureFunctions, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 9 | 81,8% |
| ⚠️ Incompatible | 0 | 0,0% |
| 🔄 Upgrade Recommended | 2 | 18,2% |
| ***Total NuGet Packages*** | ***11*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1416 |  |
| ***Total APIs Analyzed*** | ***1417*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Azure.Storage.Blobs | 12.26.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| BouncyCastle.NetCore | 2.2.1 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| DocumentFormat.OpenXml | 3.3.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| itext | 9.4.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| itext.bouncy-castle-adapter | 9.4.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| Microsoft.ApplicationInsights.WorkerService | 2.23.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| Microsoft.Azure.Functions.Worker | 2.50.0 | 2.51.0 | [Siona.Docs.csproj](#sionadocssionadocscsproj) | NuGet package upgrade is recommended |
| Microsoft.Azure.Functions.Worker.ApplicationInsights | 2.50.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore | 2.1.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| Microsoft.Azure.Functions.Worker.Extensions.Storage.Blobs | 6.8.0 |  | [Siona.Docs.csproj](#sionadocssionadocscsproj) | ✅Compatible |
| Microsoft.Azure.Functions.Worker.Sdk | 2.0.6 | 2.0.7 | [Siona.Docs.csproj](#sionadocssionadocscsproj) | NuGet package upgrade is recommended |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Uri | 1 | 100,0% | Behavioral Change |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Siona.Docs.csproj</b><br/><small>net8.0</small>"]
    click P1 "#sionadocssionadocscsproj"

```

## Project Details

<a id="sionadocssionadocscsproj"></a>
### Siona.Docs\Siona.Docs.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AzureFunctions
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 9
- **Number of Files with Incidents**: 2
- **Lines of Code**: 699
- **Estimated LOC to modify**: 1+ (at least 0,1% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Siona.Docs.csproj"]
        MAIN["<b>📦&nbsp;Siona.Docs.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#sionadocssionadocscsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1416 |  |
| ***Total APIs Analyzed*** | ***1417*** |  |

